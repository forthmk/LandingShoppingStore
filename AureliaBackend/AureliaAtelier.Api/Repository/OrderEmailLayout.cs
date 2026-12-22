using System.Globalization;
using System.Net;
using System.Text;
using AureliaAtelier.Api.Models.Dtos;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>
    /// Shared parts of the order emails. Email clients ignore most modern CSS, so the layout is tables with inline
    /// styles. Every value from the order goes through <see cref="E"/> because shoppers type some of them.
    /// </summary>
    public static class OrderEmailLayout
    {
        private const string Obsidian = "#141414";
        private const string Ivory = "#FAF9F6";
        private const string Gold = "#C8A97E";
        private const string Bronze = "#9B7B4F";
        private const string Stone = "#E7E2D8";
        private const string Muted = "#6b6660";
        private const string Serif = "Georgia,'Times New Roman',serif";
        private const string Sans = "Helvetica,Arial,sans-serif";

        /// <summary>The whole document. <paramref name="preview"/> is the line inboxes show after the subject; <paramref name="rows"/> is HTML.</summary>
        public static string Page(string title, string preview, string rows) => $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>{E(title)}</title>
            </head>
            <body style="margin:0;padding:0;background:{Ivory};">
              <div style="display:none;max-height:0;overflow:hidden;">{E(preview)}</div>
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:{Ivory};">
                <tr><td align="center" style="padding:24px 12px;">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;background:#ffffff;border:1px solid {Stone};">
                    <tr><td align="center" style="background:{Obsidian};padding:24px;font:22px/28px {Serif};letter-spacing:4px;color:{Gold};">AURELIA ATELIER</td></tr>
                    {rows}
                    <tr><td style="padding:24px 24px 32px;font:12px/18px {Sans};color:{Muted};">Keep this email for your records.</td></tr>
                  </table>
                </td></tr>
              </table>
            </body>
            </html>
            """;

        public static string Intro(string heading, string messageHtml) => $"""
            <tr><td style="padding:32px 24px 8px;">
              <p style="margin:0 0 8px;font:26px/32px {Serif};color:{Obsidian};">{E(heading)}</p>
              <p style="margin:0;font:14px/22px {Sans};color:{Muted};">{messageHtml}</p>
            </td></tr>
            """;

        /// <summary>A full-width row holding a table with these rows.</summary>
        public static string Section(string rowsHtml) => $"""
            <tr><td style="padding:12px 24px 0;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0">{rowsHtml}</table>
            </td></tr>
            """;

        public static string ItemsTable(OrderDto o)
        {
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
                        <span style="color:{Muted};font-size:12px;">{E(i.ColorName)} &middot; Size {E(i.Size)}<br>{Money(i.UnitPrice)} &times; {i.Quantity}</span>
                      </td>
                      <td valign="top" align="right" style="padding:16px 0;border-bottom:1px solid {Stone};font:bold 14px/20px {Sans};color:{Obsidian};">{Money(i.LineTotal)}</td>
                    </tr>
                    """);
            }
            return items.ToString();
        }

        public static string AmountRow(string label, string value) => $"""
            <tr>
              <td style="padding:4px 0;font:13px/20px {Sans};color:{Muted};">{E(label)}</td>
              <td align="right" style="padding:4px 0;font:13px/20px {Sans};color:{Obsidian};">{E(value)}</td>
            </tr>
            """;

        /// <summary><paramref name="line"/> draws a rule above it; leave it out right after the items, which end with one.</summary>
        public static string TotalRow(OrderDto o, bool line = true)
        {
            var style = $"padding:12px 0 0;{(line ? $"border-top:1px solid {Stone};" : "")}font:bold 17px/24px {Sans};color:{Obsidian};";
            return $"""
                <tr>
                  <td style="{style}">Order total</td>
                  <td align="right" style="{style}">{Money(o.GrandTotal)}</td>
                </tr>
                """;
        }

        /// <summary>A shaded box of label and value rows. Values are HTML, so encode them first.</summary>
        public static string Details(IReadOnlyList<(string Label, string ValueHtml)> rows)
        {
            var html = new StringBuilder();
            for (var i = 0; i < rows.Count; i++)
            {
                var border = i == rows.Count - 1 ? string.Empty : $"border-bottom:1px solid {Stone};";
                html.Append($"""
                    <tr>
                      <td valign="top" width="110" style="padding:12px 0 12px 16px;{border}font:11px/20px {Sans};color:{Bronze};text-transform:uppercase;letter-spacing:1px;">{E(rows[i].Label)}</td>
                      <td valign="top" style="padding:12px 16px;{border}font:14px/20px {Sans};color:{Obsidian};">{rows[i].ValueHtml}</td>
                    </tr>
                    """);
            }
            return $"""
                <tr><td style="padding:24px 24px 0;">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:{Ivory};border:1px solid {Stone};">{html}</table>
                </td></tr>
                """;
        }

        public static string AddressHtml(OrderDto o)
        {
            var s = o.ShippingInfo;
            return $"{E(s.FullName)}<br>{E(s.Address)}<br>{E(s.City)}, {E(s.PostalCode)}<br>{E(s.Country)}";
        }

        public static string AddressText(OrderDto o)
        {
            var s = o.ShippingInfo;
            return $"{s.FullName}, {s.Address}, {s.City}, {s.PostalCode}, {s.Country}";
        }

        public static string ItemsText(OrderDto o)
        {
            var t = new StringBuilder();
            foreach (var i in o.Items)
            {
                t.AppendLine(i.Title);
                t.AppendLine($"  {i.ColorName}, size {i.Size}");
                t.AppendLine($"  {Money(i.UnitPrice)} x {i.Quantity} = {Money(i.LineTotal)}");
            }
            return t.ToString();
        }

        public static string Money(decimal v) => "$" + v.ToString("#,##0.00", CultureInfo.InvariantCulture);

        public static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
