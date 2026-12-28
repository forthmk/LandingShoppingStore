using System.Globalization;
using System.Text;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using static AureliaAtelier.Api.Repository.OrderEmailLayout;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>The order confirmation template: products, status, payment type and time, and totals.</summary>
    public static class OrderConfirmationEmail
    {
        public static string Subject(OrderDto o) => $"Your Aurelia Atelier order {o.OrderNumber}";

        public static string Html(OrderDto o) =>
            Page(Subject(o), $"Order {o.OrderNumber}, total {Money(o.GrandTotal)}.",
                Intro($"Thank you, {o.ShippingInfo.FullName}",
                    $"We have received your order <strong>{E(o.OrderNumber)}</strong>. Here is everything you ordered.")
                + Section(ItemsTable(o))
                + Section(string.Concat(TotalLines(o).Select(l => AmountRow(l.Label, l.Value))) + TotalRow(o))
                + Details(new[]
                {
                    ("Order status", E(o.Status)),
                    ("Payment type", E(PaymentType(o))),
                    (PaymentTimeLabel(o), E(PaymentTime(o))),
                    ("Delivery", E(o.DeliveryLabel)),
                    ("Ship to", AddressHtml(o))
                }));

        /// <summary>The same content for clients that do not show HTML.</summary>
        public static string Text(OrderDto o)
        {
            var t = new StringBuilder();
            t.AppendLine("AURELIA ATELIER").AppendLine();
            t.AppendLine($"Thank you, {o.ShippingInfo.FullName}. We have received your order {o.OrderNumber}.").AppendLine();
            t.Append(ItemsText(o)).AppendLine();
            foreach (var (label, value) in TotalLines(o)) t.AppendLine($"{label}: {value}");
            t.AppendLine($"Order total: {Money(o.GrandTotal)}").AppendLine();
            t.AppendLine($"Order status: {o.Status}");
            t.AppendLine($"Payment type: {PaymentType(o)}");
            t.AppendLine($"{PaymentTimeLabel(o)}: {PaymentTime(o)}");
            t.AppendLine($"Delivery: {o.DeliveryLabel}");
            t.AppendLine($"Ship to: {AddressText(o)}");
            return t.ToString();
        }

        private static IEnumerable<(string Label, string Value)> TotalLines(OrderDto o)
        {
            yield return ("Subtotal", Money(o.Subtotal));
            if (o.DiscountAmount > 0)
                yield return (o.PromoCode == null ? "Discount" : $"Discount ({o.PromoCode})", $"-{Money(o.DiscountAmount)}");
            yield return ("Shipping", o.ShippingCost == 0 ? "Complimentary" : Money(o.ShippingCost));
            yield return ("Tax", Money(o.EstimatedTax));
        }

        // A label with the brand and last 4 digits does not say it is a card; the others name the method.
        private static string PaymentType(OrderDto o) =>
            o.PaymentLabel.Contains("••••") ? $"Card, {o.PaymentLabel}" : o.PaymentLabel;

        // Cash on Delivery is not paid yet, so the email says when it is due instead.
        private static string PaymentTimeLabel(OrderDto o) =>
            o.PaymentStatus == PaymentStatuses.DueOnDelivery ? "Payment due" : "Payment time";

        // Orders are saved in UTC, and the shopper's time zone is not known.
        private static string PaymentTime(OrderDto o) =>
            o.PaymentStatus == PaymentStatuses.DueOnDelivery ? $"{Money(o.GrandTotal)} in cash, on delivery"
            : (o.PaidAt ?? o.CreatedAt).ToString("MMMM d, yyyy 'at' h:mm tt 'UTC'", CultureInfo.InvariantCulture);
    }
}
