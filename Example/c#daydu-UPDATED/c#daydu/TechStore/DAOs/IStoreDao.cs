using System.Collections.Generic;
using TechStore.Models.Stores;

namespace TechStore.DAOs
{
    public interface IStoreDao
    {
        void Add(Store store);
        Store GetById(string id);
        List<Store> GetAll();
    }
}
