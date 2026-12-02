namespace AureliaAtelier.Api.Repository
{
    /// <summary>A business-rule error whose message is safe to show to the shopper.</summary>
    public class StoreException : Exception
    {
        public int StatusCode { get; }
        public StoreException(string message, int statusCode = 400) : base(message) { StatusCode = statusCode; }
    }
}
