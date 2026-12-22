using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace AureliaAtelier.Api.Repository
{
    /// <summary>What PayPal says about the money for one order. CaptureStatus is null when nothing was taken yet.</summary>
    public record PayPalPayment(string? CaptureId, string? CaptureStatus, DateTime? CapturedAt,
        decimal Amount, string Currency, string? CardBrand, string? CardLast4);

    public interface IPayPalClient
    {
        /// <summary>Starts a payment for the amount and returns PayPal's order id. No money moves yet.</summary>
        Task<string> CreateOrderAsync(string orderNumber, decimal amount);
        /// <summary>
        /// Takes the money the shopper approved. Safe to repeat: PayPal captures an order once.
        /// Throws <see cref="StoreException"/> when PayPal refused, so nothing was charged.
        /// Returns null when PayPal gave no clear answer, so the money may have been taken.
        /// </summary>
        Task<PayPalPayment?> CaptureAsync(string payPalOrderId);
    }

    /// <summary>PayPal's Orders v2 API (https://developer.paypal.com/api/orders/v2/).</summary>
    public class PayPalClient : IPayPalClient
    {
        private const string TokenCacheKey = "paypal-access-token";
        private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        private readonly HttpClient _http;
        private readonly PayPalSettings _settings;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PayPalClient> _logger;
        public PayPalClient(HttpClient http, PayPalSettings settings, IMemoryCache cache, ILogger<PayPalClient> logger)
        {
            _http = http; _settings = settings; _cache = cache; _logger = logger;
        }

        public async Task<string> CreateOrderAsync(string orderNumber, decimal amount)
        {
            if (!_settings.IsConfigured)
                throw new StoreException("Payments are not available yet. Please try again later.", 503);

            var body = new
            {
                Intent = "CAPTURE",
                PurchaseUnits = new[]
                {
                    new
                    {
                        InvoiceId = orderNumber,
                        Description = $"Aurelia Atelier order {orderNumber}",
                        Amount = new { CurrencyCode = Pricing.Currency, Value = amount.ToString("0.00", CultureInfo.InvariantCulture) }
                    }
                },
                PaymentSource = new
                {
                    Paypal = new
                    {
                        ExperienceContext = new
                        {
                            BrandName = "Aurelia Atelier",
                            ShippingPreference = "NO_SHIPPING", // the store already asked for the address
                            UserAction = "PAY_NOW",
                            PaymentMethodPreference = "IMMEDIATE_PAYMENT_REQUIRED"
                        }
                    }
                }
            };

            try
            {
                var (status, text) = await SendAsync(HttpMethod.Post, "v2/checkout/orders", body, Guid.NewGuid().ToString());
                if (IsSuccess(status) && JsonSerializer.Deserialize<OrderResponse>(text, Json)?.Id is { Length: > 0 } id) return id;
                _logger.LogError("PayPal did not start the payment for order {OrderNumber}: HTTP {Status} {Body}", orderNumber, (int)status, text);
            }
            catch (Exception ex) when (IsNoAnswer(ex))
            {
                _logger.LogError(ex, "Could not reach PayPal to start the payment for order {OrderNumber}.", orderNumber);
            }
            throw new StoreException("We could not reach PayPal. You have not been charged. Please try again.", 502);
        }

        public async Task<PayPalPayment?> CaptureAsync(string payPalOrderId)
        {
            var path = $"v2/checkout/orders/{Uri.EscapeDataString(payPalOrderId)}";
            var requestId = Guid.NewGuid().ToString(); // the same for both attempts, so PayPal treats them as one

            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    var (status, text) = await SendAsync(HttpMethod.Post, $"{path}/capture", new { }, requestId);
                    if (IsSuccess(status)) return ToPayment(text);

                    var issue = Issue(text);
                    if (issue == "ORDER_ALREADY_CAPTURED")
                    {
                        (status, text) = await SendAsync(HttpMethod.Get, path);
                        if (IsSuccess(status)) return ToPayment(text);
                    }
                    else if (status is HttpStatusCode.UnprocessableEntity or HttpStatusCode.NotFound)
                    {
                        _logger.LogWarning("PayPal refused the capture of {PayPalOrderId}: HTTP {Status} {Body}", payPalOrderId, (int)status, text);
                        throw new StoreException(issue == "INSTRUMENT_DECLINED"
                            ? "Your card or PayPal payment was declined. You have not been charged. Please try another way to pay."
                            : "PayPal could not complete this payment. You have not been charged. Please try again.", 402);
                    }
                    _logger.LogError("PayPal gave no clear answer for {PayPalOrderId}: HTTP {Status} {Body}", payPalOrderId, (int)status, text);
                }
                catch (Exception ex) when (IsNoAnswer(ex))
                {
                    _logger.LogError(ex, "No answer from PayPal for {PayPalOrderId}, attempt {Attempt}.", payPalOrderId, attempt);
                }
            }
            return null;
        }

        // ── HELPERS ─────────────────────────────────────────────────────────
        private async Task<(HttpStatusCode Status, string Body)> SendAsync(HttpMethod method, string path, object? body = null, string? requestId = null)
        {
            using var request = new HttpRequestMessage(method, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetTokenAsync());
            request.Headers.Add("Prefer", "return=representation");
            if (requestId != null) request.Headers.Add("PayPal-Request-Id", requestId);
            // PayPal needs a Content-Length and exactly "application/json", so this is not JsonContent.
            if (body != null)
                request.Content = new StringContent(JsonSerializer.Serialize(body, Json), Encoding.UTF8, new MediaTypeHeaderValue("application/json"));

            using var response = await _http.SendAsync(request);
            if (response.StatusCode == HttpStatusCode.Unauthorized) _cache.Remove(TokenCacheKey);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        private async Task<string> GetTokenAsync()
        {
            if (_cache.TryGetValue(TokenCacheKey, out string? cached) && cached != null) return cached;

            using var request = new HttpRequestMessage(HttpMethod.Post, "v1/oauth2/token")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string> { ["grant_type"] = "client_credentials" })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}")));

            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"PayPal refused the client id and secret: HTTP {(int)response.StatusCode}.");
            var token = JsonSerializer.Deserialize<TokenResponse>(await response.Content.ReadAsStringAsync(), Json)!;
            return _cache.Set(TokenCacheKey, token.AccessToken, TimeSpan.FromSeconds(Math.Max(1, token.ExpiresIn - 60)));
        }

        private static bool IsSuccess(HttpStatusCode status) => (int)status is >= 200 and < 300;
        private static bool IsNoAnswer(Exception ex) => ex is HttpRequestException or TaskCanceledException or JsonException;

        private static string? Issue(string body)
        {
            try { return JsonSerializer.Deserialize<ErrorResponse>(body, Json)?.Details?.FirstOrDefault()?.Issue; }
            catch (JsonException) { return null; } // a proxy error page, for example
        }

        private static PayPalPayment ToPayment(string body)
        {
            var order = JsonSerializer.Deserialize<OrderResponse>(body, Json);
            var capture = order?.PurchaseUnits?.FirstOrDefault()?.Payments?.Captures?.FirstOrDefault();
            var card = order?.PaymentSource?.Card;
            decimal.TryParse(capture?.Amount?.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount);
            return new PayPalPayment(capture?.Id, capture?.Status, capture?.CreateTime?.UtcDateTime, amount,
                capture?.Amount?.CurrencyCode ?? string.Empty, card?.Brand, card?.LastDigits);
        }

        private record TokenResponse(string AccessToken, int ExpiresIn);
        private record ErrorResponse(List<ErrorDetail>? Details);
        private record ErrorDetail(string? Issue);
        private record OrderResponse(string? Id, List<PurchaseUnit>? PurchaseUnits, PaymentSource? PaymentSource);
        private record PurchaseUnit(Payments? Payments);
        private record Payments(List<Capture>? Captures);
        private record Capture(string? Id, string? Status, Money? Amount, DateTimeOffset? CreateTime);
        private record Money(string? CurrencyCode, string? Value);
        private record PaymentSource(Card? Card);
        private record Card(string? Brand, string? LastDigits);
    }
}
