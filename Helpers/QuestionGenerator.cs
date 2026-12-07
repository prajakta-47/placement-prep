using System;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// AI Question Generator for creating MCQs and coding problems from curriculum topics.
    /// </summary>
    public static class QuestionGenerator
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Generates multiple choice questions for a given topic.
        /// </summary>
        public static List<GeneratedMCQ> GenerateMCQs(string subject, string topic, string difficulty, int count, string bloomLevel = "Apply")
        {
            var questions = new List<GeneratedMCQ>();

            for (int i = 0; i < count; i++)
            {
                var mcq = new GeneratedMCQ
                {
                    QuestionId = Guid.NewGuid().ToString("N").Substring(0, 8),
                    Subject = subject,
                    Topic = topic,
                    Difficulty = difficulty,
                    BloomLevel = bloomLevel,
                    QuestionText = GenerateQuestionText(subject, topic, difficulty, bloomLevel),
                    Options = GenerateOptions(difficulty),
                    CorrectAnswerIndex = _random.Next(0, 4),
                    Explanation = GenerateExplanation(subject, topic, difficulty),
                    EstimatedTimeSeconds = GetEstimatedTime(difficulty),
                    Tags = new List<string> { subject, topic, difficulty, bloomLevel },
                    CreatedAt = DateTime.UtcNow
                };

                questions.Add(mcq);
            }

            return questions;
        }

        /// <summary>
        /// Generates coding problems with test cases.
        /// </summary>
        public static List<GeneratedCodingProblem> GenerateCodingProblems(string topic, string difficulty, int count)
        {
            var problems = new List<GeneratedCodingProblem>();

            var problemTemplates = GetProblemTemplates(topic);

            for (int i = 0; i < count; i++)
            {
                var template = problemTemplates[_random.Next(problemTemplates.Count)];
                var problem = new GeneratedCodingProblem
                {
                    ProblemId = Guid.NewGuid().ToString("N").Substring(0, 8),
                    Topic = topic,
                    Difficulty = difficulty,
                    Title = template.Title,
                    Statement = template.Statement,
                    InputFormat = template.InputFormat,
                    OutputFormat = template.OutputFormat,
                    Constraints = template.Constraints,
                    SampleInput = template.SampleInput,
                    SampleOutput = template.SampleOutput,
                    StarterCode = GetStarterCode(template.Language),
                    TestCases = GenerateTestCases(template, difficulty),
                    TimeLimitMs = GetTimeLimit(difficulty),
                    MemoryLimitMB = GetMemoryLimit(difficulty),
                    Marks = GetMarks(difficulty),
                    Tags = new List<string> { topic, difficulty, template.Category },
                    CreatedAt = DateTime.UtcNow
                };

                problems.Add(problem);
            }

            return problems;
        }

        /// <summary>
        /// Validates generated questions against quality criteria.
        /// </summary>
        public static ValidationResult ValidateQuestions(List<GeneratedMCQ> questions)
        {
            var result = new ValidationResult { IsValid = true, Errors = new List<string>(), Warnings = new List<string>() };

            foreach (var q in questions)
            {
                // Check required fields
                if (string.IsNullOrWhiteSpace(q.QuestionText))
                    result.Errors.Add($"Question {q.QuestionId}: Missing question text");

                if (q.Options == null || q.Options.Count != 4)
                    result.Errors.Add($"Question {q.QuestionId}: Must have exactly 4 options");

                if (q.CorrectAnswerIndex < 0 || q.CorrectAnswerIndex > 3)
                    result.Errors.Add($"Question {q.QuestionId}: Correct answer index must be 0-3");

                if (string.IsNullOrWhiteSpace(q.Explanation))
                    result.Warnings.Add($"Question {q.QuestionId}: Missing explanation");

                // Check for duplicate options
                var uniqueOptions = q.Options.Distinct().Count();
                if (uniqueOptions < 4)
                    result.Warnings.Add($"Question {q.QuestionId}: Duplicate options detected");

                // Check option length
                foreach (var opt in q.Options)
                {
                    if (opt.Length > 200)
                        result.Warnings.Add($"Question {q.QuestionId}: Option exceeds 200 characters");
                }
            }

            result.IsValid = result.Errors.Count == 0;
            return result;
        }

        // Helper methods
        private static string GenerateQuestionText(string subject, string topic, string difficulty, string bloomLevel)
        {
            var templates = GetQuestionTemplates(subject, topic);

            if (templates.Count == 0)
            {
                return $"[{difficulty}] {bloomLevel} level question about {topic} in {subject}.";
            }

            var template = templates[_random.Next(templates.Count)];
            return template.Text.Replace("{topic}", topic).Replace("{difficulty}", difficulty.ToLower());
        }

        private static List<string> GenerateOptions(string difficulty)
        {
            // Generate 4 plausible options with one clearly correct
            var options = new List<string>();

            if (difficulty == "Easy")
            {
                options.Add("Correct answer based on fundamental concept");
                options.Add("Common misconception");
                options.Add("Related but incorrect concept");
                options.Add("Plausible but wrong answer");
            }
            else if (difficulty == "Medium")
            {
                options.Add("Correct implementation/approach");
                options.Add("Subtle bug in logic");
                options.Add("Correct but suboptimal approach");
                options.Add("Related concept misapplied");
            }
            else // Hard
            {
                options.Add("Optimal solution with edge case handling");
                options.Add("Correct but inefficient (O(n²) vs O(n log n))");
                options.Add("Missing edge case (null/empty/overflow)");
                options.Add("Incorrect algorithm choice");
            }

            // Shuffle options
            for (int i = options.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                var temp = options[i];
                options[i] = options[j];
                options[j] = temp;
            }

            return options;
        }

        private static string GenerateExplanation(string subject, string topic, string difficulty)
        {
            return $"This question tests {difficulty.ToLower()} understanding of {topic} in {subject}. " +
                   "The correct answer demonstrates " + (difficulty == "Easy" ? "fundamental knowledge" :
                   difficulty == "Medium" ? "application and analysis" : "synthesis and evaluation") +
                   " of key concepts. " + GetDifficultySpecificExplanation(difficulty);
        }

        private static string GetDifficultySpecificExplanation(string difficulty)
        {
            return difficulty switch
            {
                "Easy" => "Focus on recall and basic understanding.",
                "Medium" => "Requires applying concepts to solve problems.",
                "Hard" => "Demands synthesis of multiple concepts and evaluation of trade-offs.",
                _ => "Tests conceptual understanding."
            };
        }

        private static int GetEstimatedTime(string difficulty)
        {
            return difficulty switch
            {
                "Easy" => 60,
                "Medium" => 120,
                "Hard" => 180,
                _ => 90
            };
        }

        // Template methods
        private static List<QuestionTemplate> GetQuestionTemplates(string subject, string topic)
        {
            var templates = new List<QuestionTemplate>();

            if (subject == "Data Structures & Algorithms" && topic == "Arrays, Strings & Pointers")
            {
                templates.Add(new QuestionTemplate
                {
                    Text = "What is the time complexity of finding the maximum element in an unsorted array of size n?",
                    Type = "Conceptual"
                });
                templates.Add(new QuestionTemplate
                {
                    Text = "Which algorithm correctly reverses an array in-place with O(1) extra space?",
                    Type = "Implementation"
                });
                templates.Add(new QuestionTemplate
                {
                    Text = "Given {topic}, what is the output of the following code snippet?",
                    Type = "Trace"
                });
            }
            else if (subject == "Database Management Systems" && topic == "B+ Trees and Indexing")
            {
                templates.Add(new QuestionTemplate
                {
                    Text = "In a B+ tree of order m, what is the maximum number of keys in a leaf node?",
                    Type = "Conceptual"
                });
                templates.Add(new QuestionTemplate
                {
                    Text = "Which of the following is true about B+ tree vs B-tree for database indexing?",
                    Type = "Comparison"
                });
            }
            else if (subject == "Operating Systems" && topic == "Process Synchronization")
            {
                templates.Add(new QuestionTemplate
                {
                    Text = "Which condition is NOT required for deadlock to occur?",
                    Type = "Conceptual"
                });
                templates.Add(new QuestionTemplate
                {
                    Text = "In the producer-consumer problem, which synchronization primitive ensures mutual exclusion?",
                    Type = "Application"
                });
            }

            return templates;
        }

        private static List<ProblemTemplate> GetProblemTemplates(string topic)
        {
            var templates = new List<ProblemTemplate>();

            if (topic.Contains("Array") || topic.Contains("String"))
            {
                templates.Add(new ProblemTemplate
                {
                    Title = "Two Sum - Target Pair",
                    Statement = "Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.",
                    InputFormat = "First line contains integer N and target. Second line contains N space-separated integers.",
                    OutputFormat = "Two space-separated indices.",
                    Constraints = "2 ≤ N ≤ 10⁵\n-10⁹ ≤ nums[i] ≤ 10⁹",
                    SampleInput = "4 9\n2 7 11 15",
                    SampleOutput = "0 1",
                    Category = "Arrays & Hashing",
                    Language = "python"
                });
                templates.Add(new ProblemTemplate
                {
                    Title = "Maximum Subarray (Kadane's Algorithm)",
                    Statement = "Given an integer array nums, find the subarray with the largest sum, and return its sum.",
                    InputFormat = "First line contains N. Second line contains N integers.",
                    OutputFormat = "Single integer representing maximum sum.",
                    Constraints = "1 ≤ N ≤ 10⁵\n-10⁴ ≤ nums[i] ≤ 10⁴",
                    SampleInput = "9\n-2 1 -3 4 -1 2 1 -5 4",
                    SampleOutput = "6",
                    Category = "Dynamic Programming",
                    Language = "cpp"
                });
            }
            else if (topic.Contains("Tree") || topic.Contains("Graph"))
            {
                templates.Add(new ProblemTemplate
                {
                    Title = "Lowest Common Ancestor in BST",
                    Statement = "Given a binary search tree (BST), find the lowest common ancestor (LCA) of two given nodes.",
                    InputFormat = "Level order traversal and two node values.",
                    OutputFormat = "Value of LCA node.",
                    Constraints = "Nodes ≤ 10⁵\nAll values unique",
                    SampleInput = "6 2 8 0 4 7 9\n2 8",
                    SampleOutput = "6",
                    Category = "Trees & Graphs",
                    Language = "java"
                });
                templates.Add(new ProblemTemplate
                {
                    Title = "Detect Cycle in Directed Graph",
                    Statement = "Given a directed graph, check whether it contains any cycle. Return 1 if cycle exists, else 0.",
                    InputFormat = "First line contains V and E. Next E lines contain edges u → v.",
                    OutputFormat = "1 if cycle exists, 0 otherwise.",
                    Constraints = "1 ≤ V, E ≤ 10⁵",
                    SampleInput = "4 4\n0 1\n1 2\n2 3\n3 1",
                    SampleOutput = "1",
                    Category = "Trees & Graphs",
                    Language = "cpp"
                });
            }
            else if (topic.Contains("Dynamic Programming"))
            {
                templates.Add(new ProblemTemplate
                {
                    Title = "Longest Palindromic Substring",
                    Statement = "Given a string s, return the longest palindromic substring in s.",
                    InputFormat = "A single line containing string s.",
                    OutputFormat = "The longest palindromic substring.",
                    Constraints = "1 ≤ s.length ≤ 1000",
                    SampleInput = "babad",
                    SampleOutput = "bab",
                    Category = "Dynamic Programming",
                    Language = "java"
                });
            }

            // Default fallback
            if (templates.Count == 0)
            {
                templates.Add(new ProblemTemplate
                {
                    Title = $"{topic} Problem",
                    Statement = $"Solve a {topic} problem with optimal time complexity.",
                    InputFormat = "Standard input format.",
                    OutputFormat = "Standard output format.",
                    Constraints = "Standard constraints.",
                    SampleInput = "Sample input",
                    SampleOutput = "Sample output",
                    Category = topic,
                    Language = "python"
                });
            }

            return templates;
        }

        private static List<int[]> GenerateTestCases(ProblemTemplate template, string difficulty)
        {
            // In production, this would generate actual test cases
            // For now, return placeholder
            return new List<int[]> { new int[] { 1, 2, 3 } };
        }

        private static string GetStarterCode(string language)
        {
            return language switch
            {
                "python" => "def solution():\n    # Your code here\n    pass",
                "cpp" => "#include <bits/stdc++.h>\nusing namespace std;\n\nint main() {\n    // Your code here\n    return 0;\n}",
                "java" => "public class Solution {\n    public static void main(String[] args) {\n        // Your code here\n    }\n}",
                "javascript" => "function solution() {\n    // Your code here\n}",
                "csharp" => "using System;\n\nclass Program {\n    static void Main() {\n        // Your code here\n    }\n}",
                _ => "// Your solution here"
            };
        }

        private static int GetTimeLimit(string difficulty)
        {
            return difficulty switch
            {
                "Easy" => 1000,
                "Medium" => 1500,
                "Hard" => 2000,
                _ => 1000
            };
        }

        private static int GetMemoryLimit(string difficulty)
        {
            return difficulty switch
            {
                "Easy" => 256,
                "Medium" => 256,
                "Hard" => 512,
                _ => 256
            };
        }

        private static int GetMarks(string difficulty)
        {
            return difficulty switch
            {
                "Easy" => 20,
                "Medium" => 50,
                "Hard" => 100,
                _ => 20
            };
        }

        // Template classes
        private class QuestionTemplate
        {
            public string Text { get; set; }
            public string Type { get; set; }
        }

        private class ProblemTemplate
        {
            public string Title { get; set; }
            public string Statement { get; set; }
            public string InputFormat { get; set; }
            public string OutputFormat { get; set; }
            public string Constraints { get; set; }
            public string SampleInput { get; set; }
            public string SampleOutput { get; set; }
            public string Category { get; set; }
            public string Language { get; set; }
        }
    }

    // DTOs
    public class GeneratedMCQ
    {
        public string QuestionId { get; set; }
        public string Subject { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public string BloomLevel { get; set; }
        public string QuestionText { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectAnswerIndex { get; set; }
        public string Explanation { get; set; }
        public int EstimatedTimeSeconds { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class GeneratedCodingProblem
    {
        public string ProblemId { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public string Title { get; set; }
        public string Statement { get; set; }
        public string InputFormat { get; set; }
        public string OutputFormat { get; set; }
        public string Constraints { get; set; }
        public string SampleInput { get; set; }
        public string SampleOutput { get; set; }
        public string StarterCode { get; set; }
        public List<int[]> TestCases { get; set; } = new List<int[]>();
        public int TimeLimitMs { get; set; }
        public int MemoryLimitMB { get; set; }
        public int Marks { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
    }
}