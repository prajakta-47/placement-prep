using System;
using System.Collections.Generic;
using System.Web.Http;
using PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Question Generator API Controller
    /// POST /api/ai/questions/generate
    /// POST /api/ai/questions/validate
    /// </summary>
    [RoutePrefix("api/ai/questions")]
    public class QuestionGeneratorController : ApiController
    {
        /// <summary>
        /// Generates MCQs for a given topic
        /// </summary>
        [HttpPost]
        [Route("generate")]
        public IHttpActionResult GenerateQuestions(GenerateQuestionsRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.Topic))
            {
                return BadRequest("Subject and topic are required.");
            }

            if (request.Count <= 0 || request.Count > 20)
            {
                request.Count = 5;
            }

            if (string.IsNullOrWhiteSpace(request.Difficulty))
            {
                request.Difficulty = "Medium";
            }

            if (string.IsNullOrWhiteSpace(request.BloomLevel))
            {
                request.BloomLevel = "Apply";
            }

            try
            {
                var questions = QuestionGenerator.GenerateMCQs(
                    request.Subject,
                    request.Topic,
                    request.Difficulty,
                    request.Count,
                    request.BloomLevel);

                // Validate generated questions
                var validation = QuestionGenerator.ValidateQuestions(questions);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        questions = questions,
                        validation = new
                        {
                            isValid = validation.IsValid,
                            errors = validation.Errors,
                            warnings = validation.Warnings
                        },
                        subject = request.Subject,
                        topic = request.Topic,
                        difficulty = request.Difficulty,
                        bloomLevel = request.BloomLevel,
                        generatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Question generation error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Generates coding problems for a given topic
        /// </summary>
        [HttpPost]
        [Route("generate-coding")]
        public IHttpActionResult GenerateCodingProblems(GenerateCodingProblemsRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Topic))
            {
                return BadRequest("Topic is required.");
            }

            if (request.Count <= 0 || request.Count > 10)
            {
                request.Count = 3;
            }

            if (string.IsNullOrWhiteSpace(request.Difficulty))
            {
                request.Difficulty = "Medium";
            }

            try
            {
                var problems = QuestionGenerator.GenerateCodingProblems(
                    request.Topic,
                    request.Difficulty,
                    request.Count);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        problems = problems,
                        topic = request.Topic,
                        difficulty = request.Difficulty,
                        generatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Coding problem generation error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Validates generated questions against quality criteria
        /// </summary>
        [HttpPost]
        [Route("validate")]
        public IHttpActionResult ValidateQuestions(ValidateQuestionsRequest request)
        {
            if (request == null || request.Questions == null || request.Questions.Count == 0)
            {
                return BadRequest("Questions list is required.");
            }

            try
            {
                var validation = QuestionGenerator.ValidateQuestions(request.Questions);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        isValid = validation.IsValid,
                        errors = validation.Errors,
                        warnings = validation.Warnings,
                        validatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Question validation error: {ex.Message}");
                return InternalServerError(ex);
            }
        }
    }

    // Request/Response DTOs
    public class GenerateQuestionsRequest
    {
        public string Subject { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; } // Easy, Medium, Hard
        public int Count { get; set; } = 5;
        public string BloomLevel { get; set; } = "Apply"; // Remember, Understand, Apply, Analyze, Evaluate, Create
    }

    public class GenerateCodingProblemsRequest
    {
        public string Topic { get; set; }
        public string Difficulty { get; set; } // Easy, Medium, Hard
        public int Count { get; set; } = 3;
    }

    public class ValidateQuestionsRequest
    {
        public List<GeneratedMCQ> Questions { get; set; }
    }
}