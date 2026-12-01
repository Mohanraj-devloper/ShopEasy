namespace ShopEasy.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserEmail { get; set; }
        public string Status { get; set; } = "Pending";

        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}