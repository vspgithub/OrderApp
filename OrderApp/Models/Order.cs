using System;
using OrderApp.Interfaces;
using OrderApp.Events;

namespace OrderApp.Models
{
    /// <summary>
    /// Handles order placement based on incoming price ticks.
    /// Places a BUY order when price falls below a configured threshold.
    /// Ensures only one order is placed or one error is raised (thread-safe).
    /// </summary>
    public class Order : IOrder
    {
        private readonly IOrderService _orderService;
        private readonly decimal _threshold;
        private readonly int _buyQuantity; 

        private volatile bool _isCompleted = false; // Ensures visibility across threads for fast-path check
        private readonly object _lock = new object();

        public event PlacedEventHandler Placed;
        public event ErroredEventHandler Errored;

        public Order(IOrderService orderService, decimal threshold)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _threshold = threshold;
            _buyQuantity = 1; //Defaults to 1 for simplicity.
        }

        public void RespondToTick(string code, decimal price)
        {
            //Fast check(avoid locking if already completed), _isCompleted from memory (not cached value)
            if (_isCompleted)
                return;

            lock (_lock)
            {
                // Double-check inside lock (For thread safety)
                if (_isCompleted)
                    return;

                try
                {
                    // Only trigger Buy if price is below threshold
                    if (price < _threshold)
                    {
                        _orderService.Buy(code, _buyQuantity, price);
                        _isCompleted = true; //Set state first, before invoking the event (prevents re-entry if event handler throws)
                        OnPlaced(new PlacedEventArgs(code, price));
                    }
                }
                catch (Exception ex)
                {
                    _isCompleted = true; //Set State first
                    OnErrored(new ErroredEventArgs(code, price, ex));
                }
            }
        }


        /// <summary>
        /// Raises the Placed event to notify subscribers that an order has been successfully placed.
        /// </summary>
        protected virtual void OnPlaced(PlacedEventArgs e)
        {
            Placed?.Invoke(e);
        }

        /// <summary>
        /// Raises the Errored event to notify subscribers that an order has failure.
        /// </summary>
        protected virtual void OnErrored(ErroredEventArgs e)
        {
            Errored?.Invoke(e);
        }

    }
}
