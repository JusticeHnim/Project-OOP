using System.Collections.Generic;
using TechStore.Models.Products;

namespace TechStore.DAOs
{
    public interface IProductDao
    {
        void Add(Product product);
        Product GetById(string id);
        List<Product> GetAll();
    }
}
