using System.Collections.Generic;
using TechStore.Models.Orders;

namespace TechStore.DAOs.Impl
{

    public class OrderDaoInMemoryImpl : IOrderDao
    {
        private readonly Dictionary<string, Order> _orderDb = new Dictionary<string, Order>();
        private readonly List<Order> _thuTu = new List<Order>();

        public void Add(Order order)
        {
            Order cu;
            if (_orderDb.TryGetValue(order.OrderId, out cu))
                _thuTu[_thuTu.IndexOf(cu)] = order;     
            else
                _thuTu.Add(order);
            _orderDb[order.OrderId] = order;
        }

        public Order GetById(string id)
        {
            Order kq;
            return _orderDb.TryGetValue(id, out kq) ? kq : null;
        }

        public List<Order> GetAll()
        {
            return new List<Order>(_thuTu);   
        }
    }
}
