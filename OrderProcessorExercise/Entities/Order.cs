namespace OrderProcessorExercise.Entities
{
    public class Order
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal DiscountPercent { get; set; }
    }
}
