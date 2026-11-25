package TechStore.DAOs.Impl;

import TechStore.DAOs.ProductDao;
import TechStore.Models.Products.Product;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

public class ProductDaoInMemoryImpl implements ProductDao {
    private final Map<String, Product> productDb = new LinkedHashMap<>();

    @Override
    public void add(Product product) {
        productDb.put(product.getId(), product);
    }

    @Override
    public Product getById(String id) {
        return productDb.get(id);
    }

    @Override
    public List<Product> getAll() {
        return new ArrayList<>(productDb.values());
    }

    @Override
    public Map<String, Product> getMap() {
        return new LinkedHashMap<>(productDb);
    }
}
