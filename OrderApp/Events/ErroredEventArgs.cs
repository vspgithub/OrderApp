using System;
using System.IO; // Added for IO Operations.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderApp.Events
{
    public class ErroredEventArgs : ErrorEventArgs
    {
        public string Code { get; }
        public decimal Price { get; }
        public ErroredEventArgs(string code, decimal price, Exception ex) : base(ex)
        {
            Code = code;
            Price = price;
        }
    }
}
