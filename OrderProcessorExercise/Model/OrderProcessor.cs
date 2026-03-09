using OrderProcessorExercise.Entities;
using OrderProcessorExercise.Interfaces;

namespace OrderProcessorExercise.Model
{
    public class OrderProcessor : IOrderProcessor
    {
        private static readonly Dictionary<string, decimal> _coupons = new()
        {
            { "SAVE10", 10m },
            { "SAVE20", 20m },
            { "WELCOME", 15m }
        };

        public decimal CalculateTotal(IEnumerable<OrderItem> items, decimal discountPercent)
        {
            // OrderItem has quantity and UnitPrice as properties
            // The discountPercent has to be between 0 and 100

            if (items == null)
            {
                throw new ArgumentNullException(nameof(items), "La lista de productos no puede ser nula.");
            }

            if (discountPercent < 0 || discountPercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(discountPercent), "El porcentaje de descuento debe estar entre 0 y 100.");
            }

            decimal subtotal = items.Sum(item => item.Quantity * item.UnitPrice);
            decimal discountAmount = subtotal * (discountPercent / 100);
            decimal total = subtotal - discountAmount;

            return total;
        }

        public bool ValidateOrder(Order order)
        {
            // Order must not be null
            // Order customer name and customer email must not be null
            // Order items must not be null
            // Order items quantities and unit prices must be > 0

            if (order == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(order.CustomerName))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(order.CustomerEmail))
            {
                return false;
            }

            if (order.Items == null || !order.Items.Any())
            {
                return false;
            }

            if (order.Items.Any(item => item.Quantity <= 0 || item.UnitPrice <= 0))
            {
                return false;
            }

            return true;
        }

        public Order ApplyDiscount(Order order, string couponCode)
        {
            // Validate that the coupon exists
            // Calculate the total after

            if (order == null)
            {
                throw new ArgumentNullException(nameof(order), "La orden no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(couponCode))
            {
                order.DiscountPercent = 0;
                return order;
            }

            string normalizedCoupon = couponCode.Trim().ToUpper();

            if (_coupons.ContainsKey(normalizedCoupon))
            {
                order.DiscountPercent = _coupons[normalizedCoupon];
            }
            else
            {
                order.DiscountPercent = 0;
                Console.WriteLine("Cupón no válido. No se aplicará descuento.");
            }

            return order;
        }
    }
}
