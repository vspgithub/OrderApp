using OrderApp.Interfaces;
using OrderApp.Services;
using OrderApp.Models;

class Program
{
    static void Main()
    {
        IOrderService service = new OrderService();
        IOrder order = new Order(service, 1000m); //Threshold set to 1000

        order.Placed += e =>
        {
            Console.WriteLine($"Order Placed For: {e.Code} share at £{e.Price}");
        };

        order.Errored += e =>
        {
            Console.WriteLine($"Error while processing: {e.Code} share at £{e.Price} - {e.GetException().Message}");
        };

      
        // Simulate multiple ticks (multi-threaded scenario)
        Parallel.For(0, 20, i =>
        {
            order.RespondToTick("iPhone", 1010m - i);
        });

        Console.ReadLine();
    }
}

