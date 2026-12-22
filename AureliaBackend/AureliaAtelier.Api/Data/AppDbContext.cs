using System.Data;
using AureliaAtelier.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Data
{
    /// <summary>
    /// Code-first schema for the Aurelia Atelier store.
    /// Change the models here, then run:
    ///   dotnet ef migrations add &lt;Name&gt;
    ///   dotnet ef database update
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductColor> ProductColors => Set<ProductColor>();
        public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
        public DbSet<Discount> Discounts => Set<Discount>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
        public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
        public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            KeepAuditAppendOnly();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            KeepAuditAppendOnly();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>
        /// Runs the work in one transaction and commits it. If the connection drops, everything runs again from the start,
        /// so load the entities you change inside the work, and send no emails or payments from it.
        /// </summary>
        public Task<T> InTransactionAsync<T>(Func<Task<T>> work, IsolationLevel isolation = IsolationLevel.ReadCommitted) =>
            Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                ChangeTracker.Clear(); // forget what a failed attempt left behind
                await using var tx = await Database.BeginTransactionAsync(isolation);
                var result = await work();
                await tx.CommitAsync();
                return result;
            });

        private void KeepAuditAppendOnly()
        {
            if (ChangeTracker.Entries<AuditEntry>().Any(e => e.State is EntityState.Modified or EntityState.Deleted))
                throw new InvalidOperationException("Audit entries cannot be changed or deleted.");
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // ── Catalog ─────────────────────────────────────────────────────
            b.Entity<Department>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            b.Entity<Category>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            b.Entity<Product>(e =>
            {
                e.Property(x => x.Code).HasMaxLength(40).IsRequired();
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.Sku).HasMaxLength(40).IsRequired();
                e.HasIndex(x => x.Sku).IsUnique();
                e.Property(x => x.Title).HasMaxLength(200).IsRequired();
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.Property(x => x.OriginalPrice).HasPrecision(18, 2);
                e.Property(x => x.Rating).HasPrecision(3, 1);
                e.Property(x => x.Description).HasMaxLength(2000);
                e.Property(x => x.Fabric).HasMaxLength(300);
                e.Property(x => x.Care).HasMaxLength(300);
                e.Property(x => x.FitNote).HasMaxLength(300);
                e.Property(x => x.ImageUrl).HasMaxLength(500);
                e.Property(x => x.HoverImageUrl).HasMaxLength(500);

                e.HasOne(x => x.Department).WithMany(d => d.Products)
                    .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Category).WithMany(c => c.Products)
                    .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<ProductColor>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.Property(x => x.Hex).HasMaxLength(9).IsRequired();
                e.Property(x => x.ImageUrl).HasMaxLength(500);
                e.HasIndex(x => new { x.ProductId, x.Name }).IsUnique();
                e.HasOne(x => x.Product).WithMany(p => p.Colors)
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<ProductSize>(e =>
            {
                e.Property(x => x.Label).HasMaxLength(10).IsRequired();
                e.HasIndex(x => new { x.ProductId, x.Label }).IsUnique();
                e.HasOne(x => x.Product).WithMany(p => p.Sizes)
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<Discount>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(120).IsRequired();
                e.Property(x => x.Rate).HasPrecision(5, 4);
                e.Property(x => x.Scope).HasMaxLength(20).IsRequired();
                e.HasIndex(x => new { x.IsActive, x.StartsAt, x.EndsAt });
                e.HasOne(x => x.Department).WithMany()
                    .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Category).WithMany()
                    .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Product).WithMany()
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            });

            // ── Shopping ────────────────────────────────────────────────────
            b.Entity<PromoCode>(e =>
            {
                e.Property(x => x.Code).HasMaxLength(40).IsRequired();
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.Description).HasMaxLength(200);
                e.Property(x => x.DiscountRate).HasPrecision(5, 4);
            });

            b.Entity<Cart>(e =>
            {
                e.HasIndex(x => x.CartToken).IsUnique();
                e.HasOne(x => x.PromoCode).WithMany()
                    .HasForeignKey(x => x.PromoCodeId).OnDelete(DeleteBehavior.SetNull);
            });

            b.Entity<CartItem>(e =>
            {
                e.HasIndex(x => new { x.CartId, x.ProductId, x.ProductColorId, x.ProductSizeId }).IsUnique();
                e.HasOne(x => x.Cart).WithMany(c => c.Items)
                    .HasForeignKey(x => x.CartId).OnDelete(DeleteBehavior.Cascade);
                // Restrict on the catalog side avoids SQL Server "multiple cascade paths" errors.
                e.HasOne(x => x.Product).WithMany()
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ProductColor).WithMany()
                    .HasForeignKey(x => x.ProductColorId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ProductSize).WithMany()
                    .HasForeignKey(x => x.ProductSizeId).OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<WishlistItem>(e =>
            {
                e.HasIndex(x => new { x.VisitorToken, x.ProductId }).IsUnique();
                e.HasOne(x => x.Product).WithMany()
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            // ── Orders ──────────────────────────────────────────────────────
            b.Entity<Order>(e =>
            {
                e.Property(x => x.OrderNumber).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.OrderNumber).IsUnique();
                e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
                e.Property(x => x.Email).HasMaxLength(200).IsRequired();
                e.Property(x => x.Address).HasMaxLength(300).IsRequired();
                e.Property(x => x.City).HasMaxLength(100).IsRequired();
                e.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
                e.Property(x => x.Country).HasMaxLength(100).IsRequired();
                e.Property(x => x.DeliverySpeed).HasMaxLength(20);
                e.Property(x => x.DeliveryLabel).HasMaxLength(120);
                e.Property(x => x.PaymentMethod).HasMaxLength(20);
                e.Property(x => x.PaymentLabel).HasMaxLength(120);
                e.Property(x => x.PaymentStatus).HasMaxLength(20).IsRequired();
                e.Property(x => x.PayPalOrderId).HasMaxLength(40);
                e.HasIndex(x => x.PayPalOrderId).IsUnique();
                e.Property(x => x.PayPalCaptureId).HasMaxLength(40);
                e.Property(x => x.PromoCode).HasMaxLength(40);
                e.Property(x => x.Status).HasMaxLength(20);
                e.Property(x => x.Subtotal).HasPrecision(18, 2);
                e.Property(x => x.DiscountAmount).HasPrecision(18, 2);
                e.Property(x => x.ShippingCost).HasPrecision(18, 2);
                e.Property(x => x.Tax).HasPrecision(18, 2);
                e.Property(x => x.GrandTotal).HasPrecision(18, 2);
            });

            b.Entity<OrderItem>(e =>
            {
                e.Property(x => x.Sku).HasMaxLength(40);
                e.Property(x => x.Title).HasMaxLength(200);
                e.Property(x => x.ColorName).HasMaxLength(80);
                e.Property(x => x.Size).HasMaxLength(10);
                e.Property(x => x.UnitPrice).HasPrecision(18, 2);
                e.Property(x => x.LineTotal).HasPrecision(18, 2);
                e.HasOne(x => x.Order).WithMany(o => o.Items)
                    .HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Product).WithMany()
                    .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            });

            // ── Accounts ────────────────────────────────────────────────────
            b.Entity<AdminUser>(e =>
            {
                e.Property(x => x.Email).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
                e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
                e.Property(x => x.Role).HasMaxLength(20).IsRequired();
                e.Property(x => x.InviteTokenHash).HasMaxLength(64);
                e.HasIndex(x => x.InviteTokenHash).IsUnique();
            });

            // ── Audit log ───────────────────────────────────────────────────
            b.Entity<AuditEntry>(e =>
            {
                e.Property(x => x.ActorName).HasMaxLength(100).IsRequired();
                e.Property(x => x.ActorEmail).HasMaxLength(200).IsRequired();
                e.Property(x => x.Area).HasMaxLength(20).IsRequired();
                e.Property(x => x.Subject).HasMaxLength(200).IsRequired();
                e.Property(x => x.Summary).HasMaxLength(500).IsRequired();
                e.HasIndex(x => x.CreatedAt);
                // Restrict: someone with history can be deactivated, never deleted.
                e.HasOne(x => x.AdminUser).WithMany()
                    .HasForeignKey(x => x.AdminUserId).OnDelete(DeleteBehavior.Restrict);
            });

            SeedData.Apply(b);
        }
    }
}
