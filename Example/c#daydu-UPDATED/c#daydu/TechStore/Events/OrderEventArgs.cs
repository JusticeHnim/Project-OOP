using System;
using TechStore.Models.Orders;

namespace TechStore.Events
{

    public class OrderEventArgs : EventArgs
    {
        public Order Order { get; }

        public OrderEventArgs(Order order)
        {
            Order = order;
        }
    }
}
