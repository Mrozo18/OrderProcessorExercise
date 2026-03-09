using OrderProcessorExercise.Entities;

namespace OrderProcessorExercise.Interfaces
{
    public interface IOrderProcessor
    {
        decimal CalculateTotal(IEnumerable<OrderItem> items, decimal discountPercent);
        bool ValidateOrder(Order order);
        Order ApplyDiscount(Order order, string couponCode);
    }
}
