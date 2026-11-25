package TechStore.DAOs;

import TechStore.Models.Orders.Order;
import java.util.List;

public interface OrderDao {
    void add(Order order);
    Order getById(String id);
    List<Order> getAll();
}
