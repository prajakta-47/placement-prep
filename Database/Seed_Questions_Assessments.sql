-- Seed Questions and Assessments data for PlacementPrepDB

-- Seed Questions
INSERT INTO dbo.Questions (QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified) VALUES
('Aptitude', 'Quantitative Aptitude', 'Time Speed Distance', 'Medium', 'A train travelling at 72 km/h crosses a 200m long platform in 22 seconds. What is the length of the train in meters?', '{"A":"220 m","B":"240 m","C":"260 m","D":"280 m"}', 'B', 'Speed in m/s = 72 * (5/18) = 20 m/s. Total distance = speed * time = 20 * 22 = 440 m. Train length = 440 - 200 = 240 m.', NULL, 2, 0.5, 1),
('Technical', 'Data Structures', 'AVL Trees', 'Hard', 'What is the worst-case time complexity of searching for an element in an AVL tree containing N nodes, and what is its maximum height?', '{"A":"O(N) and height N","B":"O(log N) and height 1.44 log2(N)","C":"O(N log N) and height 2 log2(N)","D":"O(1) amortized and height log2(N)"}', 'B', 'AVL trees maintain a balance factor of {-1, 0, 1}, ensuring strictly O(log N) height with max bound ~ 1.44 log2(N).', NULL, 3, 1.0, 1),
('Coding', 'Dynamic Programming', 'Kadane Algorithm', 'Hard', 'Given an integer array nums, find the contiguous subarray (containing at least one number) which has the largest sum and return its sum (Kadane Algorithm).', '{"A":"O(N) time and O(1) auxiliary space","B":"O(N^2) time and O(N) auxiliary space","C":"O(N log N) divide and conquer only","D":"O(2^N) exponential time"}', 'A', 'Kadane Algorithm tracks current max ending at index i and global max in a single pass O(N) time and O(1) memory.', NULL, 5, 0.0, 1),
('Aptitude', 'Logical Reasoning', 'Syllogism', 'Easy', 'Statements: All cats are dogs. Some dogs are birds. Conclusions: I. Some cats are birds. II. No cat is a bird. Which conclusion follows?', '{"A":"Only I follows","B":"Only II follows","C":"Either I or II follows","D":"Neither I nor II follows"}', 'C', 'Subject and predicate are same in both conclusions and they form a complementary pair (Some + No) with uncertain relation.', NULL, 1, 0.25, 1),
('Technical', 'DBMS & SQL', 'Isolation Levels', 'Medium', 'Which isolation level in SQL prevents Dirty Reads and Non-Repeatable Reads, but allows Phantom Reads?', '{"A":"Read Uncommitted","B":"Read Committed","C":"Repeatable Read","D":"Serializable"}', 'C', 'Repeatable Read holds shared read locks until transaction completion, preventing non-repeatable reads while phantom rows may appear without range locks.', NULL, 2, 0.5, 1),
('Technical', 'Operating Systems', 'Deadlock Conditions', 'Medium', 'Which condition is NOT one of Coffman four conditions required for a system deadlock to occur?', '{"A":"Mutual Exclusion","B":"Hold and Wait","C":"Preemption Allowed","D":"Circular Wait"}', 'C', 'The condition is No Preemption. If preemption is allowed, deadlocks can be broken and avoided.', NULL, 2, 0.5, 1),
('Coding', 'Trees & Graphs', 'Cycle Detection', 'Medium', 'Determine if a directed graph contains a cycle using Depth First Search (DFS). What data structure tracks the current recursion call stack?', '{"A":"FIFO Queue","B":"Visited boolean array and Recursion Stack set","C":"Disjoint Set Union (DSU) without rank","D":"Adjacency matrix only"}', 'B', 'A back-edge pointing to a node currently in the recursion stack indicates a cycle in a directed graph.', NULL, 4, 0.0, 1),
('Aptitude', 'Verbal Ability', 'Antonyms', 'Easy', 'Choose the word most nearly opposite in meaning to METICULOUS:', '{"A":"Fastidious","B":"Careless","C":"Scrupulous","D":"Punctual"}', 'B', 'Meticulous means showing great attention to detail; careless is its direct antonym.', NULL, 1, 0.25, 1),
('Coding', 'Arrays & Strings', 'Two Sum', 'Easy', 'Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target. Optimal time complexity?', '{"A":"O(N^2) using nested loops","B":"O(N log N) using sorting and two pointers","C":"O(N) using a Hash Map for complements","D":"O(1) using Bit manipulation"}', 'C', 'A single pass hash map stores seen elements with their indices, resolving complementary lookups in average O(1) time.', NULL, 3, 0.0, 1),
('Technical', 'Computer Networks', 'TCP Handshake', 'Medium', 'During TCP 3-way handshake connection establishment, what sequence of packets is transmitted between client and server?', '{"A":"ACK, SYN, SYN-ACK","B":"SYN, SYN-ACK, ACK","C":"SYN, ACK, DATA","D":"FIN, ACK, FIN-ACK"}', 'B', 'Client sends SYN, server responds with SYN-ACK, and client completes handshake with ACK.', NULL, 2, 0.5, 0);

-- Seed Assessments (matching actual schema - WindowStart/WindowEnd NOT NULL)
DECLARE @Now DATETIME = GETDATE();
DECLARE @Future2 DATETIME = DATEADD(day, 2, @Now);
DECLARE @Future5 DATETIME = DATEADD(day, 5, @Now);
DECLARE @Future8 DATETIME = DATEADD(day, 8, @Now);
DECLARE @Future12 DATETIME = DATEADD(day, 12, @Now);
DECLARE @DefaultStart DATETIME = '2026-01-01 09:00:00';
DECLARE @DefaultEnd DATETIME = '2026-01-01 10:00:00';

INSERT INTO dbo.Assessments (Title, SystemCode, TrackType, TargetDepartment, TargetBatch, WindowStart, WindowEnd, DurationMinutes, PassingScore, EnableNegativeMarking, EnableFullscreenLockdown, EnableWebcamMonitor, LinkedPlacementDriveId, Status) VALUES
('TCS NQT National Qualifier 2026', 'TST-2026-001', 'Mixed', 'All Engineering Departments', 'Batch of 2025', @Future2, DATEADD(hour, 2, @Future2), 120, 60, 0, 1, 0, NULL, 'Published'),
('Amazon SDE Mock Technical Assessment', 'TST-2026-002', 'Coding', 'Computer Science & Information Tech', 'Batch of 2025', @DefaultStart, @DefaultEnd, 90, 75, 0, 1, 0, NULL, 'Published'),
('Infosys HackWithInfy Pre-Round', 'TST-2026-003', 'Coding', 'Computer Science & Information Tech', 'Batch of 2025', @Future5, DATEADD(hour, 3, @Future5), 180, 70, 0, 1, 1, NULL, 'Scheduled'),
('Cisco Network Software Assessment', 'TST-2026-004', 'Technical', 'Electronics & Communication', 'Batch of 2025', @DefaultStart, @DefaultEnd, 75, 65, 1, 1, 0, NULL, 'Published'),
('Microsoft Technical Core Diagnostic', 'TST-2026-005', 'Mixed', 'Computer Science & Information Tech', 'Batch of 2025', @Future8, DATEADD(minute, 90, @Future8), 90, 65, 0, 1, 1, NULL, 'Scheduled'),
('Cognizant GenC Quantitative Speed Drill', 'TST-2026-006', 'Aptitude', 'All Engineering Departments', 'Batch of 2025', @DefaultStart, @DefaultEnd, 60, 60, 0, 1, 0, NULL, 'Published'),
('Google Cloud Architecture & System Design', 'TST-2026-007', 'Technical', 'Computer Science & Information Tech', 'Batch of 2025', @DefaultStart, @DefaultEnd, 90, 70, 0, 1, 0, NULL, 'Draft'),
('Wipro Elite NLTH Readiness Test', 'TST-2026-008', 'Mixed', 'All Engineering Departments', 'Batch of 2025', @DefaultStart, @DefaultEnd, 95, 65, 0, 1, 0, NULL, 'Published'),
('Placement Cell Diagnostic Aptitude Test', 'TST-2026-009', 'Aptitude', 'All Engineering Departments', 'Batch of 2025', @DefaultStart, @DefaultEnd, 60, 50, 0, 1, 0, NULL, 'Published'),
('Accenture Cognitive & Technical Assessment', 'TST-2026-010', 'Mixed', 'All Engineering Departments', 'Batch of 2025', @Future12, DATEADD(minute, 90, @Future12), 90, 65, 0, 1, 1, NULL, 'Scheduled'),
('Goldman Sachs Aptitude & Financial Math Benchmark', 'TST-2026-011', 'Aptitude', 'Computer Science & Information Tech', 'Batch of 2025', @DefaultStart, @DefaultEnd, 60, 70, 0, 1, 0, NULL, 'Archived'),
('Capgemini Excelerator Technical Test', 'TST-2026-012', 'Technical', 'Computer Science & Information Tech', 'Batch of 2025', @DefaultStart, @DefaultEnd, 60, 60, 0, 1, 0, NULL, 'Draft');

-- Verify counts
SELECT 'Questions' as TableName, COUNT(*) as Count FROM dbo.Questions
UNION ALL
SELECT 'Assessments', COUNT(*) FROM dbo.Assessments;