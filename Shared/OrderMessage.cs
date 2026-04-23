namespace Shared
{
    public class OrderMessage
    {
        public int OrderId { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
