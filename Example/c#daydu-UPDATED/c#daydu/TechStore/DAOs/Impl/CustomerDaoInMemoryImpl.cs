using System.Collections.Generic;
using TechStore.Models.Customers;

namespace TechStore.DAOs.Impl
{
    public class CustomerDaoInMemoryImpl : ICustomerDao
    {
        private readonly Dictionary<string, Customer> _customerDb = new Dictionary<string, Customer>();
        private readonly List<Customer> _thuTu = new List<Customer>();

        public void Add(Customer customer)
        {
            Customer cu;
            if (_customerDb.TryGetValue(customer.Id, out cu))
                _thuTu[_thuTu.IndexOf(cu)] = customer;    
            else
                _thuTu.Add(customer);
            _customerDb[customer.Id] = customer;
        }

        public Customer GetById(string id)
        {
            Customer kq;
            return _customerDb.TryGetValue(id, out kq) ? kq : null;
        }

        public List<Customer> GetAll()
        {
            return new List<Customer>(_thuTu);   
        }
    }
}
