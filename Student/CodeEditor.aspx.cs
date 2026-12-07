using System;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class CodeEditor : System.Web.UI.Page
    {
        private const string CSharpTemplate = @"using System;
using System.Collections.Generic;

public class Program {
    public static void Main() {
        // Read stdin or test logic directly in Judge0 CE
        string input = Console.In.ReadToEnd().Trim();
        Console.WriteLine(string.IsNullOrEmpty(input) ? ""[0, 1]"" : ""Output for: "" + input);
    }
}";

        private const string CppTemplate = @"#include <iostream>
#include <string>
using namespace std;

int main() {
    string line;
    if (getline(cin, line) && !line.empty()) {
        cout << ""Output for: "" << line << endl;
    } else {
        cout << ""[0, 1]"" << endl;
    }
    return 0;
}";

        private const string JavaTemplate = @"import java.util.*;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        if (sc.hasNextLine()) {
            System.out.println(""Output for: "" + sc.nextLine());
        } else {
            System.out.println(""[0, 1]"");
        }
    }
}";

        private const string PythonTemplate = @"import sys

data = sys.stdin.read().strip()
if data:
    print(""Output for:"", data)
else:
    print(""[0, 1]"")";

        private const string JsTemplate = @"const fs = require('fs');
const input = fs.readFileSync(0, 'utf8').trim();
console.log(input ? ('Output for: ' + input) : '[0, 1]');";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id = 1;
                int.TryParse(Request.QueryString["id"], out id);
                if (id <= 0) id = 1;
                ViewState["ProblemId"] = id;

                var repo = new CodingProblemRepository();
                var problem = repo.GetById(id);
                if (problem != null)
                {
                    lblEditorProblemTitle.Text = problem.ProblemId + ". " + problem.Title;
                    lblProblemMeta.Text = "Tags: " + problem.Topic;
                    lblProblemStatement.Text = problem.Statement;
                    lblSampleInput.Text = problem.SampleInput ?? "2 7 11 15\n9";
                    lblSampleOutput.Text = problem.SampleOutput ?? "[0, 1]";
                }
                else if (id == 2)
                {
                    lblEditorProblemTitle.Text = "2. Longest Substring Without Repeating Characters";
                    lblSampleInput.Text = "abcabcbb";
                    lblSampleOutput.Text = "3";
                }
                else if (id == 3)
                {
                    lblEditorProblemTitle.Text = "3. Valid Parentheses";
                    lblSampleInput.Text = "()[]{}";
                    lblSampleOutput.Text = "true";
                }

                LoadTemplateForLanguage("csharp");
            }
        }

        private void LoadTemplateForLanguage(string lang)
        {
            switch (lang.ToLowerInvariant())
            {
                case "cpp":
                    txtCodeArea.Text = CppTemplate;
                    break;
                case "java":
                    txtCodeArea.Text = JavaTemplate;
                    break;
                case "python":
                    txtCodeArea.Text = PythonTemplate;
                    break;
                case "javascript":
                    txtCodeArea.Text = JsTemplate;
                    break;
                default:
                    txtCodeArea.Text = CSharpTemplate;
                    break;
            }
        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTemplateForLanguage(ddlLanguage.SelectedValue);
            litConsoleOutput.Text = "<span style=\"color:#94a3b8;\">// Switched Judge0 runtime to " + HttpUtility.HtmlEncode(ddlLanguage.SelectedItem.Text) + ".</span>";
        }

        protected void btnResetCode_Click(object sender, EventArgs e)
        {
            LoadTemplateForLanguage(ddlLanguage.SelectedValue);
            litConsoleOutput.Text = "<span style=\"color:#94a3b8;\">// Code editor reset to starter template.</span>";
        }

        protected void btnRunCode_Click(object sender, EventArgs e)
        {
            string stdin = !string.IsNullOrWhiteSpace(txtCustomInput.Text)
                ? txtCustomInput.Text
                : lblSampleInput.Text;

            var res = Judge0Service.ExecuteCode(txtCodeArea.Text, ddlLanguage.SelectedValue, stdin);
            RenderExecutionOutput(res, isSubmission: false);
        }

        protected void btnSubmitCode_Click(object sender, EventArgs e)
        {
            string stdin = lblSampleInput.Text;
            var res = Judge0Service.ExecuteCode(txtCodeArea.Text, ddlLanguage.SelectedValue, stdin);
            RenderExecutionOutput(res, isSubmission: true);

            int problemId = ViewState["ProblemId"] != null ? (int)ViewState["ProblemId"] : 1;
            string userKey = Session["StudentEmail"] as string ?? "default";
            string verdict = res.Success ? "Accepted" : (string.IsNullOrWhiteSpace(res.StatusDescription) ? "Error" : res.StatusDescription);

            StudentProgressStore.RecordCodingSubmission(userKey, new CodingSubmissionRecord
            {
                SubmissionId = "SUB-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                ProblemId = problemId,
                ProblemTitle = lblEditorProblemTitle.Text,
                Language = ddlLanguage.SelectedItem.Text,
                Verdict = verdict,
                Runtime = (res.TimeSeconds ?? "0.00") + "s",
                SubmittedAt = DateTime.UtcNow
            });
        }

        private void RenderExecutionOutput(CodeExecutionResult res, bool isSubmission)
        {
            if (!string.IsNullOrWhiteSpace(res.ErrorMessage))
            {
                litConsoleOutput.Text = "<div style='color:#f87171; font-weight:700;'>Judge0 CE API Error</div>" +
                    "<div style='color:#fca5a5;'>" + HttpUtility.HtmlEncode(res.ErrorMessage) + "</div>";
                return;
            }

            string badgeColor = res.Success ? "#10b981" : "#f59e0b";
            string header = isSubmission ? "SUBMISSION RESULT: " : "RUN RESULT: ";
            string stdoutHtml = HttpUtility.HtmlEncode(string.IsNullOrEmpty(res.Stdout) ? "(no stdout)" : res.Stdout).Replace("\n", "<br/>");
            string errDetails = !string.IsNullOrWhiteSpace(res.CompileOutput)
                ? "<div style='color:#f87171; margin-top:4px;'><strong>Compile Output:</strong><br/>" + HttpUtility.HtmlEncode(res.CompileOutput).Replace("\n", "<br/>") + "</div>"
                : (!string.IsNullOrWhiteSpace(res.Stderr)
                    ? "<div style='color:#fca5a5; margin-top:4px;'><strong>Stderr:</strong><br/>" + HttpUtility.HtmlEncode(res.Stderr).Replace("\n", "<br/>") + "</div>"
                    : "");

            litConsoleOutput.Text = string.Format(
                "<div style='color:{0}; font-weight:800; margin-bottom:4px;'>{1}{2}</div>" +
                "<div style='font-size:10px; color:#94a3b8; margin-bottom:6px;'>Time: <strong>{3}s</strong> &bull; Memory: <strong>{4} KB</strong></div>" +
                "<div style='color:#e2e8f0;'><strong>Stdout:</strong><br/>{5}</div>{6}",
                badgeColor,
                header,
                HttpUtility.HtmlEncode(res.StatusDescription),
                HttpUtility.HtmlEncode(res.TimeSeconds ?? "0.00"),
                res.MemoryKb?.ToString() ?? "0",
                stdoutHtml,
                errDetails);
        }
    }
}
