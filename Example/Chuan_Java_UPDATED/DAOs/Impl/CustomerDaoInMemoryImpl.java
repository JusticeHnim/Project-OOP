package TechStore.DAOs.Impl;

import TechStore.DAOs.CustomerDao;
import TechStore.Models.Customers.Customer;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

public class CustomerDaoInMemoryImpl implements CustomerDao {
    private final Map<String, Customer> customerDb = new LinkedHashMap<>();

    @Override
    public void add(Customer customer) {
        customerDb.put(customer.getId(), customer);
    }

    @Override
    public Customer getById(String id) {
        return customerDb.get(id);
    }

    @Override
    public List<Customer> getAll() {
        return new ArrayList<>(customerDb.values());
    }

    @Override
    public Map<String, Customer> getMap() {
        return new LinkedHashMap<>(customerDb);
    }
}
