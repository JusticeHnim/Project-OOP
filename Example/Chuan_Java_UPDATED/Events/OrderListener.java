package TechStore.Events;

import java.util.EventListener;
public interface OrderListener extends EventListener {
    void onOrderCompleted (OrderEvent event);
}
