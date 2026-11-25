package TechStore.DAOs;

import TechStore.Models.Customers.Customer;
import java.util.List;
import java.util.Map;

public interface CustomerDao {
    void add(Customer customer);
    Customer getById(String id);
    List<Customer> getAll();
    Map<String, Customer> getMap();
}
