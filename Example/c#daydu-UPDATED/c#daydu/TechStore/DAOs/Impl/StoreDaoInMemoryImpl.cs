using System.Collections.Generic;
using TechStore.Models.Stores;

namespace TechStore.DAOs.Impl
{
    public class StoreDaoInMemoryImpl : IStoreDao
    {
        private readonly Dictionary<string, Store> _storeDb = new Dictionary<string, Store>();
        private readonly List<Store> _thuTu = new List<Store>();

        public void Add(Store store)
        {
            Store cu;
            if (_storeDb.TryGetValue(store.StoreId, out cu))
                _thuTu[_thuTu.IndexOf(cu)] = store;   
            else
                _thuTu.Add(store);
            _storeDb[store.StoreId] = store;
        }

        public Store GetById(string id)
        {
            Store kq;
            return _storeDb.TryGetValue(id, out kq) ? kq : null;
        }

        public List<Store> GetAll()
        {
            return new List<Store>(_thuTu);   
        }
    }
}
