package TechStore.DAOs.Impl;

import TechStore.DAOs.StoreDao;
import TechStore.Models.Stores.Store;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

public class StoreDaoInMemoryImpl implements StoreDao {
    private final Map<String, Store> storeDb = new LinkedHashMap<>();

    @Override
    public void add(Store store) {
        storeDb.put(store.getStoreId(), store);
    }

    @Override
    public Store getById(String id) {
        return storeDb.get(id);
    }

    @Override
    public List<Store> getAll() {
        return new ArrayList<>(storeDb.values());
    }
}
