# Placement Prep — AI-Powered Placement Preparation Platform

Placement Prep is an AI-powered placement preparation platform designed to help students become job-ready through structured practice, personalized feedback, and placement readiness tracking. It brings together student preparation, faculty monitoring, and administrative management in one platform.

The project is being developed as part of **Enterprise Computing Through .NET Framework (CE545)** using ASP.NET Web Forms and C#.

## Project Objectives

- Provide a centralized platform for placement preparation.
- Help students improve aptitude, reasoning, coding, and interview skills.
- Support resume analysis and identify skill gaps.
- Provide assessment results, performance insights, and personalized improvement recommendations.
- Enable faculty to monitor student progress and generate reports.
- Allow administrators to manage users, companies, question banks, assessments, and platform information.

## Platform Modules

### 1. Student Portal

Designed to help students prepare for placement opportunities through guided learning and practice.

- **Student Onboarding:** Academic background, target companies, and skill assessment.
- **Student Dashboard:** Preparation overview, scheduled tests, progress tracking, and upcoming deadlines.
- **Aptitude Practice:** Quantitative aptitude, logical reasoning, verbal ability, and data interpretation.
- **Coding Practice:** Coding problems, online coding environment, and submission feedback.
- **Resume Analyzer:** Resume upload, ATS-oriented evaluation, skill extraction, and improvement suggestions.
- **AI Mock Interviews:** Technical, behavioral, system design, and business case interview preparation.
- **Test Results and Review:** Scores, accuracy, question breakdown, and step-by-step explanations.
- **Feedback Hub:** Performance feedback, strengths, improvement areas, and review reports.
- **Placement Readiness:** Skill-gap identification and a structured improvement roadmap.

### 2. Faculty Portal

Designed to help faculty members and placement coordinators monitor student preparation and placement readiness.

- Faculty dashboard and batch-level overview.
- Student management and individual student profiles.
- Student performance and readiness tracking.
- Curriculum and assessment management.
- Company directory and placement-related information.
- Batch reports and analytics.
- Test scheduling and announcements.
- Report generation and export.
- System activity and administrative insights.

### 3. Admin Portal

Designed to provide centralized management and oversight of the platform.

- Admin dashboard and platform overview.
- User management.
- Student management.
- Question bank management, including aptitude, technical, and coding questions.
- Test and assessment management.
- Company management and placement drive information.
- Reports and analytics.
- AI configuration and prompt management.
- System logs and activity monitoring.

## Technology Stack

| Component | Technology |
|---|---|
| Frontend | HTML, CSS,|
| Backend | C# |
| Web Framework | ASP.NET Web Forms |
| Runtime | .NET Framework 4.7.2 |
| Database Design | SQL Server |
| Development Environment | Visual Studio |
| Build Tool | MSBuild |
| Version Control | Git and GitHub |

## Current .NET Implementation

The current implementation focuses on building the web application interface and implementing server-side functionality using C#.

The development scope includes:

- Reusable ASP.NET Web Forms master pages.
- Shared navigation and consistent page layouts.
- Separate portal layouts for relevant user roles.
- Server-side event handling and application logic.
- C# collections for managing in-memory data.
- SQL Server schema scripts for database design.
- UI styling and interactive behavior using CSS and JavaScript.

**Database Status:** This implementation uses thread-safe in-memory collections (`StudentProgressStore`, `UserRepository`, `QuestionRepository`, `FacultyDataStore`) and ASP.NET Session state, requiring zero external SQL Server setup to run. SQL Server DDL scripts remain available under `Database/` for optional future migration.

**AI & Execution Status:** Google AI Studio (Gemini API) powers live AI Mock Interviews (`Student/LiveInterview.aspx`), AI Resume Parsing & ATS Scoring (`Student/ResumeAnalyzer.aspx`, `Student/ResumeViewer.aspx`, `Student/AIResumeAnalysis.aspx`), and the AI Resume Builder (`Student/ResumeBuilder.aspx`). Judge0 CE powers live code execution (`Student/CodeEditor.aspx`).

## Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio with ASP.NET and .NET Framework development support.
- .NET Framework 4.7.2 Developer Pack.
- Git.

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/prajakta-47/placement-prep.git
   ```

2. Navigate to the cloned project directory.

3. Open the solution file (`.sln`) in Visual Studio.

4. Restore or verify the required project references.

5. Set the appropriate `.aspx` page as the startup page.

6. Build the application using **Build → Build Solution**.

7. Run the application using IIS Express.

## C# Collections Architecture & Implementation

As part of **Enterprise Computing Through .NET Framework (CE545)**, this project demonstrates production-grade C# generic and concurrent collections (`System.Collections.Generic`, `System.Collections.Concurrent`) across its data access, business logic, and UI presentation layers:

| Collection Type | Practical Platform Use Case | Implementation Location |
|---|---|---|
| `Dictionary<TKey, TValue>` | O(1) indexed primary key lookups, fast credential validation, user/student retrieval, question lookup by code (`QB-APT-0001`), and role-to-route resolution. | [`AuthHelper.cs`](file:///Helpers/AuthHelper.cs), [`StudentRepository.cs`](file:///Helpers/StudentRepository.cs), [`UserRepository.cs`](file:///Helpers/UserRepository.cs), [`QuestionRepository.cs`](file:///Helpers/QuestionRepository.cs), [`FacultyDataStore.cs`](file:///Models/FacultyDataStore.cs), [`TestReview.aspx.cs`](file:///Student/TestReview.aspx.cs), [`Notifications.aspx.cs`](file:///Student/Notifications.aspx.cs) |
| `HashSet<T>` | Mathematical set algebra: `IntersectWith` (matching skills), `ExceptWith` (skill gaps / deficits), `UnionWith` (combined competencies), `IsSubsetOf` (drive eligibility), and O(1) uniqueness checks (emails, enrollment IDs, bookmarked questions). | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`SkillGapAnalysis.aspx.cs`](file:///Student/SkillGapAnalysis.aspx.cs), [`StudentRepository.cs`](file:///Helpers/StudentRepository.cs), [`UserRepository.cs`](file:///Helpers/UserRepository.cs), [`FacultyDataStore.cs`](file:///Models/FacultyDataStore.cs), [`TestReview.aspx.cs`](file:///Student/TestReview.aspx.cs) |
| `Queue<T>` | FIFO scheduling queue for mock & campus interviews, sequential log ingestion buffer, and real-time proctoring event processing pipelines. | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`AuthHelper.cs`](file:///Helpers/AuthHelper.cs), [`AuditLogRepository.cs`](file:///Helpers/AuditLogRepository.cs), [`FacultyDataStore.cs`](file:///Models/FacultyDataStore.cs) |
| `Stack<T>` | LIFO navigation history tracking candidate question review jumps ("Back to Previously Visited Question") and undo/redo stacks. | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`TestReview.aspx.cs`](file:///Student/TestReview.aspx.cs) |
| `SortedDictionary<TKey, TValue>` | Auto-sorted key-value structures maintaining student CGPA leaderboards, cutoffs, and percentile rankings in descending order. | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`StudentRepository.cs`](file:///Helpers/StudentRepository.cs) |
| `LinkedList<T>` | Doubly-linked sequential question traversal allowing O(1) next and previous question palette movement without index recomputation. | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`TestReview.aspx.cs`](file:///Student/TestReview.aspx.cs) |
| `ConcurrentDictionary<TKey, TValue>` & `ConcurrentQueue<T>` | Thread-safe in-memory caching and proctor anomaly event streaming under concurrent multi-user campus drive activity. | [`PlacementCollectionEngine.cs`](file:///Helpers/PlacementCollectionEngine.cs), [`PasswordResetService.cs`](file:///Helpers/PasswordResetService.cs) |

## Learning Outcomes

- ASP.NET Web Forms application development.
- C# programming and server-side event handling.
- Generic and concurrent collections (`Dictionary`, `HashSet`, `Queue`, `Stack`, `SortedDictionary`, `LinkedList`).
- Set algebra operations (`IntersectWith`, `ExceptWith`, `UnionWith`, `IsSubsetOf`).
- Master pages and reusable UI components.
- Multi-role application design (Admin, Faculty, Student).
- SQL Server schema design.
- Git-based version control and collaborative development.

## Future Enhancements

- Integrate SQL Server for persistent data storage.
- Implement authentication and role-based authorization.
- Connect student, faculty, and admin workflows.
- Implement assessment creation, test evaluation, and performance tracking.
- Integrate resume parsing and AI-based feedback services.
- Add coding evaluation and mock interview integrations.
- Develop comprehensive reporting and placement analytics.

## Project Information

- **Project Name:** Placement Prep
- **Course:** Enterprise Computing Through .NET Framework (CE545)
- **Framework:** ASP.NET Web Forms
- **.NET Version:** .NET Framework 4.7.2

## Contributors

Developed as an academic project focused on placement preparation, web application development, and .NET technologies.

## License

This project is intended for academic and educational purposes. A specific open-source license can be added if the project is distributed publicly.


## APIs & Keys Used

### 1. AI Engine — Google AI Studio (Gemini) + Free OpenAI-Compatible Fallback (Pollinations / Groq / OpenRouter)
- **Used For:**
  - **AI Mock Interviewer (`Student/LiveInterview.aspx`):** Conducts multi-stage adaptive interviews, asks follow-up questions continuously until the student clicks **End Interview**, and generates the structured rubric evaluation for `InterviewFeedback.aspx` and `FeedbackHub.aspx`.
  - **AI Resume Parser & ATS Analyzer (`Student/ResumeAnalyzer.aspx`, `Student/ResumeViewer.aspx`, `Student/AIResumeAnalysis.aspx`):** Parses uploaded `.pdf` / `.docx` / `.txt` resumes, extracts structured skills/experience/education, and computes ATS match scores & action plans.
  - **AI Resume Builder (`Student/ResumeBuilder.aspx`):** Generates tailored summaries, rewrites experience/project bullets in STAR format, and suggests ATS keywords.
- **Configuration (`Web.config` `<appSettings>`):**
  ```xml
  <!-- Auto tries Gemini first (if GeminiApiKey is valid) and automatically falls back to OpenAiCompatibleUrl -->
  <add key="AiProvider" value="Auto" />
  <add key="GeminiApiKey" value="YOUR_GOOGLE_AI_STUDIO_API_KEY" />
  <add key="GeminiModel" value="gemini-2.5-flash" />
  <add key="OpenAiCompatibleUrl" value="https://text.pollinations.ai/openai" />
  <add key="OpenAiCompatibleKey" value="" />
  <add key="OpenAiCompatibleModel" value="openai" />
  ```
- **Free Provider Options:**
  1. **Pollinations AI (Default Fallback — Zero API Key Needed):** `OpenAiCompatibleUrl = https://text.pollinations.ai/openai`, `OpenAiCompatibleKey = ""`, `OpenAiCompatibleModel = openai`. Works out-of-the-box without signup.
  2. **Groq (Free Tier, No Credit Card):** Get a free key at `https://console.groq.com`, set `AiProvider = OpenAICompatible`, `OpenAiCompatibleUrl = https://api.groq.com/openai/v1/chat/completions`, `OpenAiCompatibleModel = llama-3.3-70b-versatile`, and put your key in `OpenAiCompatibleKey` (or `secrets.config`).
  3. **OpenRouter (Free `:free` Models):** Get a free key at `https://openrouter.ai`, set `OpenAiCompatibleUrl = https://openrouter.ai/api/v1/chat/completions`, and pick any `:free` model ID.
  4. **Google AI Studio (Gemini):** Get a free key at `https://aistudio.google.com/apikey` and set `GeminiApiKey` in `secrets.config` (gitignored) or `Web.config` / `GEMINI_API_KEY` env var.

### 2. Judge0 CE API (Free Public Sandbox)
- **Used For:** Real multi-language code compilation and execution (`C#`, `C++`, `Java`, `Python`, `JavaScript`) in `Student/CodeEditor.aspx`.
- **Endpoint Used:** `https://ce.judge0.com/submissions?base64_encoded=false&wait=true`
- **API Key:** Not required for the public `ce.judge0.com` endpoint. If using a RapidAPI-hosted Judge0 instance, set `Judge0ApiUrl` and `Judge0ApiKey` in `Web.config`:
  ```xml
  <add key="Judge0ApiUrl" value="https://ce.judge0.com" />
  <add key="Judge0ApiKey" value="" />
  ```

### 3. Free Browser / Client-Side APIs (No API Key Required)
- **Web Speech API (`SpeechRecognition` / `SpeechSynthesis`):** Optional voice dictation for student answers and spoken AI interviewer questions inside `Student/LiveInterview.aspx`.
- **html2pdf.js (`0.10.1` via cdnjs):** Client-side PDF export for resumes built in `Student/ResumeBuilder.aspx`.
