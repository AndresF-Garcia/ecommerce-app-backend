namespace Orders.API.Application.Contracts
{
    public class CreateOrderRequest
    {
        public string? CustomerEmail { get; set; }
        public List<CreateOrderItem> Items { get; set; } = new();
    }

    public class CreateOrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
