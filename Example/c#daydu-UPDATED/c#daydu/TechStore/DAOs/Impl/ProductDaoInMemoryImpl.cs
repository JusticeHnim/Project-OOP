using System.Collections.Generic;
using TechStore.Models.Products;

namespace TechStore.DAOs.Impl
{
    public class ProductDaoInMemoryImpl : IProductDao
    {
        private readonly Dictionary<string, Product> _productDb = new Dictionary<string, Product>();
        private readonly List<Product> _thuTu = new List<Product>();

        public void Add(Product product)
        {
            Product cu;
            if (_productDb.TryGetValue(product.Id, out cu))
                _thuTu[_thuTu.IndexOf(cu)] = product;    
            else
                _thuTu.Add(product);
            _productDb[product.Id] = product;
        }

        public Product GetById(string id)
        {
            Product kq;
            return _productDb.TryGetValue(id, out kq) ? kq : null;
        }

        public List<Product> GetAll()
        {
            return new List<Product>(_thuTu);   
        }
    }
}
