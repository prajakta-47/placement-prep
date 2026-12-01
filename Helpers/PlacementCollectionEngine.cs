using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Placement Collection Engine.
    /// Demonstrates and manages generic collections (Dictionary, HashSet, Queue, Stack, SortedDictionary, LinkedList)
    /// and concurrent collections for in-memory operations across the placement preparation platform.
    /// Aligned with Enterprise Computing Through .NET Framework (CE545).
    /// </summary>
    public static class PlacementCollectionEngine
    {
        #region 1. HashSet<T> — Skill Competency & Set Algebra Engine

        /// <summary>
        /// Result of a mathematical set comparison between candidate skills and target role requirements.
        /// </summary>
        public class SkillSetComparisonResult
        {
            public HashSet<string> AcquiredSkills { get; set; }
            public HashSet<string> MatchingSkills { get; set; }
            public HashSet<string> MissingSkills { get; set; }
            public HashSet<string> RequiredSkills { get; set; }
            public int MatchPercentage { get; set; }
            public bool IsFullyQualified { get; set; }
        }

        /// <summary>
        /// Performs mathematical set algebra (Intersection, Difference, Subset) on student skills.
        /// </summary>
        public static SkillSetComparisonResult AnalyzeSkillGap(
            IEnumerable<string> studentSkills,
            IEnumerable<string> requiredSkills)
        {
            var studentSet = new HashSet<string>(studentSkills ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            var requiredSet = new HashSet<string>(requiredSkills ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            // SET INTERSECTION: Skills that candidate already has that match the role requirements
            var matching = new HashSet<string>(studentSet, StringComparer.OrdinalIgnoreCase);
            matching.IntersectWith(requiredSet);

            // SET DIFFERENCE: Required skills that the candidate currently lacks (the skill gap)
            var missing = new HashSet<string>(requiredSet, StringComparer.OrdinalIgnoreCase);
            missing.ExceptWith(studentSet);

            // SET UNION: Full union of candidate skills and required skills
            var combinedUniverse = new HashSet<string>(studentSet, StringComparer.OrdinalIgnoreCase);
            combinedUniverse.UnionWith(requiredSet);

            // Set subset check: does the candidate satisfy 100% of prerequisites?
            bool isQualified = requiredSet.Count > 0 && requiredSet.IsSubsetOf(studentSet);

            int matchPct = requiredSet.Count > 0
                ? (int)Math.Round((double)matching.Count / requiredSet.Count * 100.0)
                : 100;

            return new SkillSetComparisonResult
            {
                AcquiredSkills = studentSet,
                MatchingSkills = matching,
                MissingSkills = missing,
                RequiredSkills = requiredSet,
                MatchPercentage = Math.Min(100, Math.Max(0, matchPct)),
                IsFullyQualified = isQualified
            };
        }

        #endregion

        #region 2. Queue<T> — FIFO Interview & Assessment Scheduling Queue

        /// <summary>
        /// Represents a student waiting in queue for a technical mock interview or live company interview.
        /// </summary>
        public class InterviewQueueTicket
        {
            public int TicketId { get; set; }
            public string StudentRollNo { get; set; }
            public string StudentName { get; set; }
            public string TargetRole { get; set; }
            public DateTime EnqueuedAt { get; set; }
            public string Priority { get; set; } // "High", "Normal"
        }

        /// <summary>
        /// In-memory First-In-First-Out (FIFO) queue for candidate interview dispatch.
        /// </summary>
        public class InterviewCandidateQueue
        {
            private readonly Queue<InterviewQueueTicket> _queue = new Queue<InterviewQueueTicket>();
            private readonly object _lock = new object();
            private int _ticketCounter = 1000;

            public int Count
            {
                get
                {
                    lock (_lock) { return _queue.Count; }
                }
            }

            public InterviewQueueTicket EnqueueCandidate(string rollNo, string name, string role, string priority = "Normal")
            {
                lock (_lock)
                {
                    var ticket = new InterviewQueueTicket
                    {
                        TicketId = ++_ticketCounter,
                        StudentRollNo = rollNo,
                        StudentName = name,
                        TargetRole = role,
                        EnqueuedAt = DateTime.UtcNow,
                        Priority = priority
                    };
                    _queue.Enqueue(ticket);
                    return ticket;
                }
            }

            public InterviewQueueTicket DequeueCandidate()
            {
                lock (_lock)
                {
                    return _queue.Count > 0 ? _queue.Dequeue() : null;
                }
            }

            public InterviewQueueTicket PeekNext()
            {
                lock (_lock)
                {
                    return _queue.Count > 0 ? _queue.Peek() : null;
                }
            }

            public List<InterviewQueueTicket> GetAllQueued()
            {
                lock (_lock)
                {
                    return _queue.ToList();
                }
            }

            public int GetPosition(string rollNo)
            {
                lock (_lock)
                {
                    int pos = 1;
                    foreach (var item in _queue)
                    {
                        if (string.Equals(item.StudentRollNo, rollNo, StringComparison.OrdinalIgnoreCase))
                        {
                            return pos;
                        }
                        pos++;
                    }
                    return -1;
                }
            }
        }

        #endregion

        #region 3. Stack<T> — LIFO Navigation History & Undo Buffer

        /// <summary>
        /// Last-In-First-Out (LIFO) stack for tracking candidate question review jump history.
        /// Enables 'Jump Back to Previously Visited Question' and 'Undo Navigation'.
        /// </summary>
        public class QuestionReviewNavigationStack
        {
            private readonly Stack<int> _history = new Stack<int>();

            public int Count => _history.Count;

            public void PushVisit(int questionNumber)
            {
                if (_history.Count == 0 || _history.Peek() != questionNumber)
                {
                    _history.Push(questionNumber);
                }
            }

            public int? PopPrevious()
            {
                if (_history.Count > 1)
                {
                    _history.Pop(); // Remove current
                    return _history.Peek(); // Return previous
                }
                if (_history.Count == 1)
                {
                    return _history.Pop();
                }
                return null;
            }

            public int? PeekCurrent()
            {
                return _history.Count > 0 ? (int?)_history.Peek() : null;
            }

            public void Clear()
            {
                _history.Clear();
            }

            public List<int> ToList()
            {
                return _history.ToList();
            }
        }

        #endregion

        #region 4. SortedDictionary<TKey, TValue> — Leaderboards & Score Ranks

        /// <summary>
        /// Automatically ordered key-value collection for student CGPA leaderboards and percentiles.
        /// Keys are stored in sorted order.
        /// </summary>
        public class PlacementLeaderboard<TStudent>
        {
            // Stores descending score/CGPA -> list of students with that exact score
            private readonly SortedDictionary<decimal, List<TStudent>> _scoreIndex =
                new SortedDictionary<decimal, List<TStudent>>(Comparer<decimal>.Create((x, y) => y.CompareTo(x)));

            private readonly object _lock = new object();

            public void AddOrUpdate(decimal score, TStudent student)
            {
                lock (_lock)
                {
                    if (!_scoreIndex.ContainsKey(score))
                    {
                        _scoreIndex[score] = new List<TStudent>();
                    }
                    _scoreIndex[score].Add(student);
                }
            }

            public List<TStudent> GetTopN(int n)
            {
                lock (_lock)
                {
                    var results = new List<TStudent>();
                    foreach (var pair in _scoreIndex)
                    {
                        foreach (var student in pair.Value)
                        {
                            results.Add(student);
                            if (results.Count >= n)
                            {
                                return results;
                            }
                        }
                    }
                    return results;
                }
            }

            public decimal? GetCutoffScoreForTopPercent(double topPercent)
            {
                lock (_lock)
                {
                    int totalStudents = _scoreIndex.Values.Sum(v => v.Count);
                    if (totalStudents == 0) return null;

                    int targetCount = (int)Math.Ceiling(totalStudents * (topPercent / 100.0));
                    int runningCount = 0;

                    foreach (var pair in _scoreIndex)
                    {
                        runningCount += pair.Value.Count;
                        if (runningCount >= targetCount)
                        {
                            return pair.Key;
                        }
                    }

                    return _scoreIndex.Keys.LastOrDefault();
                }
            }
        }

        #endregion

        #region 5. LinkedList<T> — Bidirectional Assessment Question Traversal

        /// <summary>
        /// Doubly-linked list for question palette traversal, allowing O(1) next and previous node navigation.
        /// </summary>
        public class SequentialQuestionFlow
        {
            private readonly LinkedList<int> _questions = new LinkedList<int>();

            public SequentialQuestionFlow(IEnumerable<int> questionNumbers)
            {
                if (questionNumbers != null)
                {
                    foreach (var q in questionNumbers)
                    {
                        _questions.AddLast(q);
                    }
                }
            }

            public int? GetNextQuestion(int currentQuestion)
            {
                var node = _questions.Find(currentQuestion);
                return node?.Next != null ? (int?)node.Next.Value : null;
            }

            public int? GetPreviousQuestion(int currentQuestion)
            {
                var node = _questions.Find(currentQuestion);
                return node?.Previous != null ? (int?)node.Previous.Value : null;
            }

            public int? First => _questions.First?.Value;
            public int? Last => _questions.Last?.Value;
            public int TotalQuestions => _questions.Count;
        }

        #endregion

        #region 6. Inverted Index using Dictionary<TKey, HashSet<TValue>>

        /// <summary>
        /// Multi-value dictionary / inverted index mapping categories, tags, or topics to unique element IDs.
        /// Enables instant O(1) tag lookup.
        /// </summary>
        public class InvertedIndex<TKey, TValue>
        {
            private readonly Dictionary<TKey, HashSet<TValue>> _map;
            private readonly object _lock = new object();

            public InvertedIndex(IEqualityComparer<TKey> comparer = null)
            {
                _map = new Dictionary<TKey, HashSet<TValue>>(comparer ?? EqualityComparer<TKey>.Default);
            }

            public void Add(TKey key, TValue value)
            {
                lock (_lock)
                {
                    if (!_map.ContainsKey(key))
                    {
                        _map[key] = new HashSet<TValue>();
                    }
                    _map[key].Add(value);
                }
            }

            public void Remove(TKey key, TValue value)
            {
                lock (_lock)
                {
                    if (_map.TryGetValue(key, out var set))
                    {
                        set.Remove(value);
                        if (set.Count == 0)
                        {
                            _map.Remove(key);
                        }
                    }
                }
            }

            public HashSet<TValue> GetValues(TKey key)
            {
                lock (_lock)
                {
                    if (_map.TryGetValue(key, out var set))
                    {
                        return new HashSet<TValue>(set);
                    }
                    return new HashSet<TValue>();
                }
            }

            public List<TKey> GetAllKeys()
            {
                lock (_lock)
                {
                    return _map.Keys.ToList();
                }
            }
        }

        #endregion

        #region 7. Concurrent Collections — Thread-Safe Event Pipeline

        /// <summary>
        /// Thread-safe in-memory sliding buffer for proctoring and audit events.
        /// </summary>
        public class ConcurrentAuditPipeline
        {
            private readonly ConcurrentQueue<string> _eventQueue = new ConcurrentQueue<string>();
            private readonly ConcurrentDictionary<string, int> _actorEventCounts = new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            private const int MaxCapacity = 200;

            public void PushEvent(string actor, string message)
            {
                var entry = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] ({1}) {2}", DateTime.UtcNow, actor, message);
                _eventQueue.Enqueue(entry);

                _actorEventCounts.AddOrUpdate(actor, 1, (k, existing) => existing + 1);

                // Keep bounded size (drop oldest if above capacity)
                while (_eventQueue.Count > MaxCapacity && _eventQueue.TryDequeue(out _)) { }
            }

            public List<string> GetRecentEvents(int limit = 50)
            {
                return _eventQueue.Reverse().Take(limit).ToList();
            }

            public int GetEventCountForActor(string actor)
            {
                return _actorEventCounts.TryGetValue(actor, out int count) ? count : 0;
            }
        }

        #endregion
    }
}
