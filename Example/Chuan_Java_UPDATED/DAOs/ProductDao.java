package TechStore.DAOs;

import TechStore.Models.Products.Product;
import java.util.List;
import java.util.Map;

public interface ProductDao {
    void add(Product product);
    Product getById(String id);
    List<Product> getAll();
    Map<String, Product> getMap();
}
