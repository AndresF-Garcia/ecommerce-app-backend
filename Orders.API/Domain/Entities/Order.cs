namespace Orders.API.Domain.Entities
{
    /// <summary>
    /// Orden de compra.
    /// </summary>
    public class Order
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public string? CustomerEmail { get; set; } // null si anónimo
        public List<OrderItem> Items { get; set; } = new();
        public double Total => Items.Sum(i => i.UnitPrice * i.Quantity);
    }
}
