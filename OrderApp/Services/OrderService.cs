using OrderApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OrderApp.Services
{
    //Implemented the service Class to Buy and Sell
    public class OrderService : IOrderService
    {
        public void Buy(string code, int quantity, decimal price)
        {
            // Call the Buy API to store these values in DB.
            Console.WriteLine($"BUY: {code}, Qty: {quantity}, Price: {price}");
        }

        public void Sell(string code, int quantity, decimal price)
        {
            // Call the Sell API to store these values in DB.
            Console.WriteLine($"SELL: {code}, Qty: {quantity}, Price: {price}");
        }
    }
}
