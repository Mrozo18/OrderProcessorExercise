using OrderProcessorExercise.Entities;
using OrderProcessorExercise.Interfaces;
using OrderProcessorExercise.Model;

namespace OrderProcessorExercise
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IOrderProcessor processor = new OrderProcessor();

            Console.WriteLine("=== SISTEMA DE PEDIDOS ===");
            Console.Write("Ingrese el nombre del cliente: ");
            string customerName = Console.ReadLine();

            Console.Write("Ingrese el email del cliente: ");
            string customerEmail = Console.ReadLine();

            Order order = new Order
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                Items = new List<OrderItem>()
            };
            
            string continuar = "S";

            while (continuar.ToUpper() == "S")
            {
                Console.Write("Ingrese el nombre del producto: ");
                string productName = Console.ReadLine();

                Console.Write("Ingrese la cantidad: ");
                int quantity;

                if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
                {
                    Console.Write("Precio inválido. Ingrese un valor mayor a 0: ");
                }

                Console.Write("Ingrese el precio unitario: ");
                decimal unitPrice;
                while (!decimal.TryParse(Console.ReadLine(), out unitPrice) || unitPrice <= 0)
                {
                    Console.Write("Precio inválido. Ingrese un valor mayor a 0: ");
                }

                order.Items.Add(new OrderItem
                {
                    ProductName = productName,
                    Quantity = quantity,
                    UnitPrice = unitPrice
                });

                Console.Write("¿Desea agregar otro producto? (S/N): ");
                continuar = Console.ReadLine();
            }

            Console.Write("Ingrese el cupón (o deje vacío si no tiene): ");
            string couponCode = Console.ReadLine();

            try
            {
                bool isValidOrder = processor.ValidateOrder(order);

                if (!isValidOrder)
                {
                    Console.WriteLine("La orden no es válida.");
                    return;
                }

                Order finalOrder = processor.ApplyDiscount(order, couponCode);

                Console.WriteLine("\n=== RESUMEN DEL PEDIDO ===");
                Console.WriteLine("Cliente: " + finalOrder.CustomerName);
                Console.WriteLine("Email: " + finalOrder.CustomerEmail);

                Console.WriteLine("\nProductos:");
                foreach (OrderItem item in finalOrder.Items)
                {
                    decimal itemTotal = item.Quantity * item.UnitPrice;
                    Console.WriteLine("- " + item.ProductName +
                                      " | Cantidad: " + item.Quantity +
                                      " | Precio: " + item.UnitPrice +
                                      " | Total: " + itemTotal);
                }

                decimal subtotal = processor.CalculateTotal(finalOrder.Items, 0);
                decimal totalFinal = processor.CalculateTotal(finalOrder.Items, finalOrder.DiscountPercent);

                Console.WriteLine("\nSubtotal: " + subtotal);
                Console.WriteLine("Descuento aplicado: " + finalOrder.DiscountPercent + "%");
                Console.WriteLine("Total final: " + totalFinal);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}