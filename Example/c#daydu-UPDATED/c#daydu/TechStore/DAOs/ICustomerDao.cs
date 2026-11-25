using System.Collections.Generic;
using TechStore.Models.Customers;

namespace TechStore.DAOs
{

    public interface ICustomerDao
    {
        void Add(Customer customer);
        Customer GetById(string id);
        List<Customer> GetAll();
    }
}
