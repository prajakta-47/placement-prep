using System;

namespace PlacementPrep.Data
{
    public enum ChangeKind
    {
        Created,
        Updated,
        Deleted
    }

    /// <summary>
    /// Custom delegate type: invoked by a repository after a successful create/update/delete.
    /// Subscribers (e.g. the audit logger) attach to the repository's static Changed event.
    /// </summary>
    public delegate void EntityChangedHandler<T>(ChangeKind kind, T entity);

    /// <summary>
    /// Custom delegate type for validation rules. Returns an error message, or null when valid.
    /// Rules are combined into a multicast delegate and evaluated in order.
    /// </summary>
    public delegate string ValidationRule<T>(T entity);

    public class ValidationFailedException : Exception
    {
        public ValidationFailedException(string message) : base(message) { }
    }
}
