package TechStore.DAOs.Impl;

import TechStore.DAOs.OrderDao;
import TechStore.Models.Orders.Order;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

public class OrderDaoInMemoryImpl implements OrderDao {
    private final Map<String, Order> orderDb = new LinkedHashMap<>();

    @Override
    public void add(Order order) {
        orderDb.put(order.getOrderId(), order);
    }

    @Override
    public Order getById(String id) {
        return orderDb.get(id);
    }

    @Override
    public List<Order> getAll() {
        return new ArrayList<>(orderDb.values());
    }
}
