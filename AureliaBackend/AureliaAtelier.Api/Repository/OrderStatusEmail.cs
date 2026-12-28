using System.Text;
using AureliaAtelier.Api.Models;
using AureliaAtelier.Api.Models.Dtos;
using static AureliaAtelier.Api.Repository.OrderEmailLayout;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>The template for an order status change. For Delivery shows the address the shopper gave at checkout.</summary>
    public static class OrderStatusEmail
    {
        public static string Subject(OrderDto o) => o.Status == OrderStatuses.ForDelivery
            ? $"Your Aurelia Atelier order {o.OrderNumber} is for delivery"
            : $"Your Aurelia Atelier order {o.OrderNumber} is pending";

        public static string Html(OrderDto o)
        {
            var details = new List<(string, string)> { ("Order status", $"<strong>{E(o.Status)}</strong>") };
            if (o.Status == OrderStatuses.ForDelivery) details.Add(("Deliver to", AddressHtml(o)));
            details.Add(("Delivery", E(o.DeliveryLabel)));

            return Page(Subject(o), Message(o),
                Intro(Heading(o), E(Message(o)))
                + Details(details)
                + Section(ItemsTable(o))
                + Section(TotalRow(o, line: false)));
        }

        public static string Text(OrderDto o)
        {
            var t = new StringBuilder();
            t.AppendLine("AURELIA ATELIER").AppendLine();
            t.AppendLine(Heading(o)).AppendLine(Message(o)).AppendLine();
            t.AppendLine($"Order status: {o.Status}");
            if (o.Status == OrderStatuses.ForDelivery) t.AppendLine($"Deliver to: {AddressText(o)}");
            t.AppendLine($"Delivery: {o.DeliveryLabel}").AppendLine();
            t.Append(ItemsText(o)).AppendLine();
            t.AppendLine($"Order total: {Money(o.GrandTotal)}");
            return t.ToString();
        }

        private static string Heading(OrderDto o) =>
            o.Status == OrderStatuses.ForDelivery ? "Your order is for delivery" : "Your order is pending";

        private static string Message(OrderDto o) => o.Status == OrderStatuses.ForDelivery
            ? $"Hello {o.ShippingInfo.FullName}, order {o.OrderNumber} is now for delivery to the address you gave us at checkout.{CashNote(o)}"
            : $"Hello {o.ShippingInfo.FullName}, we are preparing order {o.OrderNumber}. We will email you when it is for delivery.";

        private static string CashNote(OrderDto o) =>
            o.PaymentStatus == PaymentStatuses.DueOnDelivery ? $" Please have {Money(o.GrandTotal)} ready in cash." : string.Empty;
    }
}
