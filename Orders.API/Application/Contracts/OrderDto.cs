namespace Orders.API.Application.Contracts
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CustomerEmail { get; set; }
        public double Total { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductTitle { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}
