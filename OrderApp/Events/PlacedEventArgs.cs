using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderApp.Events
{
    public class PlacedEventArgs
    {
        public string Code { get; }
        public decimal Price { get; }
        public PlacedEventArgs(string code, decimal price)
        {
            Code = code;
            Price = price;
        }
    }
}
