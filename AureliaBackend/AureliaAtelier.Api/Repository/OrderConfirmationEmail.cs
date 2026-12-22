using System.Globalization;
using System.Net;
using System.Text;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// The order confirmation template: products, payment type and time, and totals.
    /// Email clients ignore most modern CSS, so the layout is tables with inline styles.
    /// Every value from the order goes through <see cref="E"/> because shoppers type some of them.
    /// </summary>
    public static class OrderConfirmationEmail
    {
        private const string Obsidian = "#141414";
        private const string Ivory = "#FAF9F6";
        private const string Gold = "#C8A97E";
        private const string Bronze = "#9B7B4F";
        private const string Stone = "#E7E2D8";
        private const string Serif = "Georgia,'Times New Roman',serif";
        private const string Sans = "Helvetica,Arial,sans-serif";

        public static string Subject(OrderDto o) => $"Your Aurelia Atelier order {o.OrderNumber}";

        public static string Html(OrderDto o)
        {
            var s = o.ShippingInfo;
            var items = new StringBuilder();
            foreach (var i in o.Items)
            {
                var image = i.Image.Length == 0 ? string.Empty
                    : $"""<img src="{E(i.Image)}" width="72" alt="{E(i.Title)}" style="display:block;width:72px;border:0;border-radius:8px;">""";
                items.Append($"""
                    <tr>
                      <td width="88" valign="top" style="padding:16px 0;border-bottom:1px solid {Stone};">{image}</td>
                      <td valign="top" style="padding:16px 12px 16px 0;border-bottom:1px solid {Stone};font:14px/20px {Sans};color:{Obsidian};">
                        <strong>{E(i.Title)}</strong><br>
                        <span style="color:#6b6660;font-size:12px;">{E(i.ColorName)} &middot; Size {E(i.Size)}<br>{Money(i.UnitPrice)} &times; {i.Quantity}</span>
                      </td>
                      <td valign="top" align="right" style="padding:16px 0;border-bottom:1px solid {Stone};font:bold 14px/20px {Sans};color:{Obsidian};">{Money(i.LineTotal)}</td>
                    </tr>
                    """);
            }

            var totals = new StringBuilder();
            foreach (var (label, value) in TotalLines(o))
                totals.Append($"""
                    <tr>
                      <td style="padding:4px 0;font:13px/20px {Sans};color:#6b6660;">{E(label)}</td>
                      <td align="right" style="padding:4px 0;font:13px/20px {Sans};color:{Obsidian};">{E(value)}</td>
                    </tr>
                    """);

            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8">
                  <meta name="viewport" content="width=device-width, initial-scale=1">
                  <title>{E(Subject(o))}</title>
                </head>
                <body style="margin:0;padding:0;background:{Ivory};">
                  <div style="display:none;max-height:0;overflow:hidden;">Order {E(o.OrderNumber)}, total {Money(o.GrandTotal)}.</div>
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:{Ivory};">
                    <tr><td align="center" style="padding:24px 12px;">
                      <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;background:#ffffff;border:1px solid {Stone};">
                        <tr><td align="center" style="background:{Obsidian};padding:24px;font:22px/28px {Serif};letter-spacing:4px;color:{Gold};">AURELIA ATELIER</td></tr>
                        <tr><td style="padding:32px 24px 8px;">
                          <p style="margin:0 0 8px;font:26px/32px {Serif};color:{Obsidian};">Thank you, {E(s.FullName)}</p>
                          <p style="margin:0;font:14px/22px {Sans};color:#6b6660;">We have received your order <strong style="color:{Obsidian};">{E(o.OrderNumber)}</strong>. Here is everything you ordered.</p>
                        </td></tr>
                        <tr><td style="padding:8px 24px 0;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0">{items}</table>
                        </td></tr>
                        <tr><td style="padding:16px 24px 0;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0">
                            {totals}
                            <tr>
                              <td style="padding:12px 0 0;border-top:1px solid {Stone};font:bold 17px/24px {Sans};color:{Obsidian};">Order total</td>
                              <td align="right" style="padding:12px 0 0;border-top:1px solid {Stone};font:bold 17px/24px {Sans};color:{Obsidian};">{Money(o.GrandTotal)}</td>
                            </tr>
                          </table>
                        </td></tr>
                        <tr><td style="padding:28px 24px 0;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:{Ivory};border:1px solid {Stone};">
                            {Detail("Payment type", E(PaymentType(o)))}
                            {Detail("Payment time", E(PaymentTime(o)))}
                            {Detail("Delivery", E(o.DeliveryLabel))}
                            {Detail("Ship to", $"{E(s.FullName)}<br>{E(s.Address)}<br>{E(s.City)}, {E(s.PostalCode)}<br>{E(s.Country)}", last: true)}
                          </table>
                        </td></tr>
                        <tr><td style="padding:24px 24px 32px;font:12px/18px {Sans};color:#6b6660;">Keep this email for your records. Your order number is {E(o.OrderNumber)}.</td></tr>
                      </table>
                    </td></tr>
                  </table>
                </body>
                </html>
                """;
        }

        /// <summary>The same content for clients that do not show HTML.</summary>
        public static string Text(OrderDto o)
        {
            var s = o.ShippingInfo;
            var t = new StringBuilder();
            t.AppendLine("AURELIA ATELIER").AppendLine();
            t.AppendLine($"Thank you, {s.FullName}. We have received your order {o.OrderNumber}.").AppendLine();
            foreach (var i in o.Items)
            {
                t.AppendLine(i.Title);
                t.AppendLine($"  {i.ColorName}, size {i.Size}");
                t.AppendLine($"  {Money(i.UnitPrice)} x {i.Quantity} = {Money(i.LineTotal)}");
            }
            t.AppendLine();
            foreach (var (label, value) in TotalLines(o)) t.AppendLine($"{label}: {value}");
            t.AppendLine($"Order total: {Money(o.GrandTotal)}").AppendLine();
            t.AppendLine($"Payment type: {PaymentType(o)}");
            t.AppendLine($"Payment time: {PaymentTime(o)}");
            t.AppendLine($"Delivery: {o.DeliveryLabel}");
            t.AppendLine($"Ship to: {s.FullName}, {s.Address}, {s.City}, {s.PostalCode}, {s.Country}");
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

        // Wallet labels already name the method; a card label is only the brand and last 4 digits.
        private static string PaymentType(OrderDto o) =>
            o.PaymentMethod == PaymentMethods.Card ? $"Card, {o.PaymentLabel}" : o.PaymentLabel;

        // Orders are saved in UTC, and the shopper's time zone is not known.
        private static string PaymentTime(OrderDto o) =>
            o.CreatedAt.ToString("MMMM d, yyyy 'at' h:mm tt 'UTC'", CultureInfo.InvariantCulture);

        private static string Detail(string label, string valueHtml, bool last = false) => $"""
            <tr>
              <td valign="top" width="110" style="padding:12px 0 12px 16px;{(last ? "" : $"border-bottom:1px solid {Stone};")}font:11px/20px {Sans};color:{Bronze};text-transform:uppercase;letter-spacing:1px;">{label}</td>
              <td valign="top" style="padding:12px 16px;{(last ? "" : $"border-bottom:1px solid {Stone};")}font:14px/20px {Sans};color:{Obsidian};">{valueHtml}</td>
            </tr>
            """;

        private static string Money(decimal v) => "$" + v.ToString("#,##0.00", CultureInfo.InvariantCulture);

        private static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
