namespace Orders.API.Domain.Entities
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductTitle { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}
