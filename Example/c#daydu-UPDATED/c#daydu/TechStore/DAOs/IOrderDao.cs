using System.Collections.Generic;
using TechStore.Models.Orders;

namespace TechStore.DAOs
{
    public interface IOrderDao
    {
        void Add(Order order);
        Order GetById(string id);
        List<Order> GetAll();
    }
}
