namespace AureliaAtelier.Api.Models.Dtos
{
    public class AuditQuery
    {
        /// <summary>Products | Discounts | Orders | Staff | SignIn. Empty = everything.</summary>
        public string? Area { get; set; }
        /// <summary>Matches the person, the summary or the subject.</summary>
        public string? Search { get; set; }
        /// <summary>First moment to include, with a time zone.</summary>
        public DateTimeOffset? From { get; set; }
        /// <summary>First moment to leave out, with a time zone.</summary>
        public DateTimeOffset? Before { get; set; }
        public int Page { get; set; } = 1;
    }

    /// <summary>One field that changed. <see cref="From"/> is null for something new, <see cref="To"/> for something deleted.</summary>
    public record AuditChange(string Field, string? From, string? To);

    public class AuditEntryDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string ActorEmail { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<AuditChange> Changes { get; set; } = new();
    }

    public class AuditPageDto
    {
        public List<AuditEntryDto> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }
}
