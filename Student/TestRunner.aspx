<%@ Page Title="Assessment Runner" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="TestRunner.aspx.cs"
    Inherits="PlacementPrep.TestRunner" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Assessment Runner | Placement Prep</title>
    <style>
        .runner-grid {
            display: grid;
            grid-template-columns: 1fr 270px;
            gap: 18px;
            align-items: start;
        }
        @media (max-width: 960px) { .runner-grid { grid-template-columns: 1fr; } }
        .runner-card {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 20px;
        }
        .runner-option {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 11px 14px;
            border: 1.5px solid #e2e8f0;
            border-radius: 8px;
            margin-bottom: 10px;
            cursor: pointer;
            font-size: 12px;
            transition: all 0.15s ease;
        }
        .runner-option:hover { border-color: #08796e; background: #f0fdf9; }
        .runner-option.selected { border-color: #08796e; background: #ecfdf5; font-weight: 600; }
        .runner-opt-letter {
            width: 24px;
            height: 24px;
            border-radius: 50%;
            background: #f1f5f9;
            display: grid;
            place-items: center;
            font-weight: 800;
            font-size: 11px;
            color: #334155;
            flex-shrink: 0;
        }
        .runner-option.selected .runner-opt-letter {
            background: #08796e;
            color: #fff;
        }
        .runner-palette {
            display: grid;
            grid-template-columns: repeat(5, 1fr);
            gap: 8px;
        }
        .runner-pal-btn {
            height: 34px;
            border-radius: 6px;
            border: 1px solid #cbd5e1;
            background: #f8fafc;
            font-weight: 700;
            font-size: 11px;
            cursor: pointer;
        }
        .runner-pal-btn.answered { background: #d1fae5; border-color: #10b981; color: #065f46; }
        .runner-pal-btn.current { background: #08796e; border-color: #08796e; color: #fff; }
    </style>
    <script type="text/javascript">
        var questions = <%= QuestionsJson ?? "[]" %>;
        var currentIndex = 0;
        var answers = {};
        var totalSeconds = <%= DurationSeconds %>;
        var elapsedSeconds = 0;
        var timerHandle = null;

        function renderQuestion() {
            if (!questions || questions.length === 0) return;
            var q = questions[currentIndex];
            document.getElementById("q-counter").innerText = "Question " + q.number + " of " + questions.length;
            document.getElementById("q-topic").innerText = q.topic + " • " + q.difficulty;
            document.getElementById("q-prompt").innerText = q.prompt;

            var opts = [
                { key: "A", text: q.optionA },
                { key: "B", text: q.optionB },
                { key: "C", text: q.optionC },
                { key: "D", text: q.optionD }
            ];

            var html = "";
            opts.forEach(function (o) {
                var isSel = answers[q.questionId] === o.key;
                html += '<div class="runner-option' + (isSel ? ' selected' : '') + '" onclick="selectOption(' + q.questionId + ', \'' + o.key + '\')">';
                html += '<span class="runner-opt-letter">' + o.key + '</span>';
                html += '<span>' + escapeHtml(o.text || "") + '</span>';
                html += '</div>';
            });
            document.getElementById("q-options").innerHTML = html;

            document.getElementById("btn-prev").disabled = (currentIndex === 0);
            document.getElementById("btn-next").style.display = (currentIndex < questions.length - 1) ? "inline-flex" : "none";
            renderPalette();
        }

        function escapeHtml(str) {
            var div = document.createElement("div");
            div.innerText = str;
            return div.innerHTML;
        }

        function selectOption(qId, key) {
            answers[qId] = key;
            renderQuestion();
        }

        function clearCurrentChoice() {
            var q = questions[currentIndex];
            if (q) {
                delete answers[q.questionId];
                renderQuestion();
            }
        }

        function jumpTo(idx) {
            currentIndex = idx;
            renderQuestion();
        }

        function prevQuestion() {
            if (currentIndex > 0) { currentIndex--; renderQuestion(); }
        }

        function nextQuestion() {
            if (currentIndex < questions.length - 1) { currentIndex++; renderQuestion(); }
        }

        function renderPalette() {
            var pal = document.getElementById("q-palette");
            var html = "";
            var answeredCount = 0;
            questions.forEach(function (q, idx) {
                var isAns = !!answers[q.questionId];
                if (isAns) answeredCount++;
                var cls = "runner-pal-btn" + (idx === currentIndex ? " current" : (isAns ? " answered" : ""));
                html += '<button type="button" class="' + cls + '" onclick="jumpTo(' + idx + ')">' + (idx + 1) + '</button>';
            });
            pal.innerHTML = html;
            document.getElementById("q-answered-summary").innerText = answeredCount + " / " + questions.length + " Answered";
        }

        function prepareSubmit() {
            document.getElementById("<%= hfAnswersJson.ClientID %>").value = JSON.stringify(answers);
            document.getElementById("<%= hfElapsedSeconds.ClientID %>").value = elapsedSeconds;
            return true;
        }

        function startCountdown() {
            var remaining = totalSeconds;
            timerHandle = setInterval(function () {
                elapsedSeconds++;
                if (remaining > 0) remaining--;
                var m = Math.floor(remaining / 60);
                var s = remaining % 60;
                document.getElementById("runner-timer").innerText = (m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s;
                if (remaining === 0) {
                    clearInterval(timerHandle);
                    prepareSubmit();
                    document.getElementById("<%= btnSubmitTest.ClientID %>").click();
                }
            }, 1000);
        }

        document.addEventListener("DOMContentLoaded", function () {
            renderQuestion();
            startCountdown();
        });
    </script>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-results-container">
        <asp:HiddenField ID="hfTestTitle" runat="server" />
        <asp:HiddenField ID="hfTestCategory" runat="server" />
        <asp:HiddenField ID="hfQuestionIds" runat="server" />
        <asp:HiddenField ID="hfAnswersJson" runat="server" />
        <asp:HiddenField ID="hfElapsedSeconds" runat="server" />
        <asp:HiddenField ID="hfTotalSeconds" runat="server" />

        <div class="live-stage-tracker" style="margin-bottom:16px;">
            <div>
                <span class="student-pill-count"><asp:Label ID="lblCategoryTag" runat="server" /></span>
                <strong style="margin-left:8px; font-size:14px;"><asp:Label ID="lblTestTitle" runat="server" /></strong>
            </div>
            <div style="font-size:13px; font-weight:800; color:#08796e;">
                Time Remaining: <span id="runner-timer">--:--</span>
            </div>
        </div>

        <div class="runner-grid">
            <div class="runner-card">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
                    <strong id="q-counter" style="font-size:13px; color:var(--stu-teal);">Question 1</strong>
                    <span id="q-topic" class="student-pill-count">Topic</span>
                </div>

                <p id="q-prompt" style="font-size:14px; font-weight:600; color:#0f172a; line-height:1.6; margin:0 0 18px;"></p>

                <div id="q-options"></div>

                <div style="display:flex; justify-content:space-between; align-items:center; margin-top:18px; padding-top:14px; border-top:1px solid #f1f5f9;">
                    <div style="display:flex; gap:8px;">
                        <button type="button" id="btn-prev" class="stu-btn-outline" onclick="prevQuestion();">&larr; Previous</button>
                        <button type="button" class="stu-btn-outline" onclick="clearCurrentChoice();">Clear Choice</button>
                    </div>
                    <div style="display:flex; gap:8px;">
                        <button type="button" id="btn-next" class="stu-btn-secondary" onclick="nextQuestion();">Next Question &rarr;</button>
                        <asp:Button ID="btnSubmitTest" runat="server" Text="Submit Assessment" CssClass="stu-btn-primary" OnClientClick="return prepareSubmit();" OnClick="btnSubmitTest_Click" />
                    </div>
                </div>
            </div>

            <aside class="runner-card">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
                    <strong style="font-size:12px;">Question Palette</strong>
                    <span id="q-answered-summary" style="font-size:10.5px; color:#059669; font-weight:700;">0 Answered</span>
                </div>
                <div id="q-palette" class="runner-palette"></div>
            </aside>
        </div>
    </div>
</asp:Content>
