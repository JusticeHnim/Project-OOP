package TechStore.Events;
import TechStore.Models.Orders.Order;

import java.util.EventObject;
public class OrderEvent extends EventObject {
    private final Order order;
    public OrderEvent(Object source, Order order) {
        super(source);
        this.order = order;
    }
    public Order getOrder() {
        return order;
    }
}
