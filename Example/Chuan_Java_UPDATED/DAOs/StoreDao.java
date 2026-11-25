package TechStore.DAOs;

import TechStore.Models.Stores.Store;
import java.util.List;

public interface StoreDao {
    void add(Store store);
    Store getById(String id);
    List<Store> getAll();
}
