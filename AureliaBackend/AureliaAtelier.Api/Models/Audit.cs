namespace AureliaAtelier.Api.Models
{
    /// <summary>Which part of the admin an <see cref="AuditEntry"/> belongs to.</summary>
    public static class AuditAreas
    {
        public const string Products = "Products";
        public const string Discounts = "Discounts";
        public const string Orders = "Orders";
        public const string Staff = "Staff";
        public const string SignIn = "SignIn";

        public static readonly string[] Values = { Products, Discounts, Orders, Staff, SignIn };
    }

    /// <summary>
    /// One thing a staff member did in the admin. Rows are only ever added: <c>AppDbContext</c> refuses to
    /// change or delete them.
    /// </summary>
    public class AuditEntry
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>Null when the system did it, such as creating the first owner.</summary>
        public int? AdminUserId { get; set; }
        public AdminUser? AdminUser { get; set; }
        /// <summary>Name and email as they were at the time.</summary>
        public string ActorName { get; set; } = string.Empty;
        public string ActorEmail { get; set; } = string.Empty;
        /// <summary>One of <see cref="AuditAreas"/>.</summary>
        public string Area { get; set; } = string.Empty;
        /// <summary>What was changed: a product code, a discount id, an order number or a staff email.</summary>
        public string Subject { get; set; } = string.Empty;
        /// <summary>Full sentence without the actor, for example "Deleted the product Silk Blouse."</summary>
        public string Summary { get; set; } = string.Empty;
        /// <summary>JSON list of { field, from, to }, or null when the summary says it all.</summary>
        public string? Changes { get; set; }
    }
}
