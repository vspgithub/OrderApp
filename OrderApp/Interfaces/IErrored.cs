using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderApp.Events;

namespace OrderApp.Interfaces
{
    public interface IErrored
    {
        event ErroredEventHandler Errored;
    }

    public delegate void ErroredEventHandler(ErroredEventArgs e);
}
