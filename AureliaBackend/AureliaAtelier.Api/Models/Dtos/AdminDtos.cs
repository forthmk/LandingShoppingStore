namespace AureliaAtelier.Api.Models.Dtos
{
    // ── Products (admin) ────────────────────────────────────────────────────
    public class AdminProductQuery
    {
        public string? Department { get; set; }
        public string? Category { get; set; }
        public string? Search { get; set; }
    }

    public class AdminProductDto
    {
        public string Code { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        /// <summary>Catalog price before any sale.</summary>
        public decimal Price { get; set; }
        /// <summary>What shoppers pay now (equals <see cref="Price"/> when no sale applies).</summary>
        public decimal SalePrice { get; set; }
        public string? SaleName { get; set; }
        public decimal? SaleRate { get; set; }
        public string Image { get; set; } = string.Empty;
        public List<string> Sizes { get; set; } = new();
        public List<ColorDto> Colors { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class NewColorRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Hex { get; set; } = string.Empty;
    }

    public class CreateProductRequest
    {
        public string Title { get; set; } = string.Empty;
        /// <summary>Optional. Generated from the department when blank.</summary>
        public string? Sku { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Fabric { get; set; } = string.Empty;
        public string Care { get; set; } = string.Empty;
        public string FitNote { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? HoverImageUrl { get; set; }
        public List<string> Sizes { get; set; } = new();
        public List<NewColorRequest> Colors { get; set; } = new();
    }

    // ── Discounts (admin) ───────────────────────────────────────────────────
    public class DiscountDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        /// <summary>20 = 20% off.</summary>
        public decimal Percent { get; set; }
        public string Scope { get; set; } = string.Empty;
        /// <summary>Department, category or product title the discount targets; "Entire store" for All.</summary>
        public string Target { get; set; } = string.Empty;
        public string? ProductCode { get; set; }
        public DateTime? StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
        public bool IsActive { get; set; }
        /// <summary>Live | Scheduled | Ended | Paused</summary>
        public string Status { get; set; } = string.Empty;
    }

    public class CreateDiscountRequest
    {
        public string Name { get; set; } = string.Empty;
        /// <summary>1–90 (percent off).</summary>
        public decimal Percent { get; set; }
        /// <summary>All | Department | Category | Product</summary>
        public string Scope { get; set; } = "All";
        /// <summary>Department name, category name or product code, depending on <see cref="Scope"/>.</summary>
        public string? Target { get; set; }
        /// <summary>First day of the sale (inclusive, UTC). Null = now.</summary>
        public DateOnly? StartDate { get; set; }
        /// <summary>Last day of the sale (inclusive, UTC). Null = no end.</summary>
        public DateOnly? EndDate { get; set; }
    }

    public class SetDiscountActiveRequest
    {
        public bool IsActive { get; set; }
    }
}
