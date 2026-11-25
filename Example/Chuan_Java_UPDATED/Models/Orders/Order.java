package TechStore.Models.Orders;

import TechStore.Interfaces.Discountable;
import TechStore.Models.Customers.Customer;
import TechStore.Models.Employees.Employee;
import TechStore.Models.Products.Product;
import TechStore.Models.Stores.Store;

import java.time.LocalDate;
import java.util.List;

public class Order {
    private String orderId;
    private LocalDate orderDate;
    private OrderStatus status;
    private Customer customer;
    private Employee employee;
    private Store store;
    private List <OrderItem> items;

    public Order(String orderId, LocalDate orderDate, OrderStatus status, Customer customer, Employee employee, Store store, List<OrderItem> items) {
        this.orderId = orderId;
        this.orderDate = orderDate;
        this.status = status;
        this.customer = customer;
        this.employee = employee;
        this.store = store;
        this.items = items;
    }
    public String getOrderId() {
        return orderId;
    }
    public LocalDate getDate() {
        return orderDate;
    }
    public OrderStatus getStatus() {
        return status;
    }
    public Customer getCustomer() {
        return customer;
    }
    public Employee getEmployee() {
        return employee;
    }
    public Store getStore() {
        return store;
    }
    public List<OrderItem> getItems() {
        return items;
    }
    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }
    public void setOrderDate(LocalDate orderDate) {
        this.orderDate = orderDate;
    }
    public void setStatus(OrderStatus status) {
        this.status = status;
    }
    public boolean isCompleted() { return status == OrderStatus.COMPLETED; }
    public void setCustomer(Customer customer) {
        this.customer = customer;
    }

    public void setEmployee(Employee employee) {
        this.employee = employee;
    }

    public void setStore(Store store) {
        this.store = store;
    }
    public void setItems(List<OrderItem> items) {
        this.items = items;
    }
    public void themSanPham(Product sanPham, int soLuong){
        if (soLuong <= 0)
            throw new IllegalArgumentException("Số lượng mua của đơn " + orderId + " phải lớn > 0");
        this.items.add(new OrderItem(sanPham, soLuong));
    }
    public double getTotalPrice() {
        double subtotal = items.stream().mapToDouble(OrderItem::getSubTotal).sum();
        double discountRate = 0.0;
        if (customer instanceof Discountable) {
            discountRate = ((Discountable) customer).getDiscountRate();
        }
        return subtotal * (1.0 - discountRate);
    }

    @Override
    public String toString(){
        String res = "Mã đơn: " + orderId + " Ngày tạo: " + orderDate + " Trạng thái: " + status +
                "\nKhách hàng: " + customer.getName() + " Nhân viên lập đơn: " + employee.getName() +
                "\nChi nhánh: " + store.getStoreName() + " Chi tiết đơn hàng: \n";
        for (OrderItem item : items){
            res += "-" + item.toString() + "\n";
        }
        res += "Tổng tiền thanh toán: " + getTotalPrice();
        return res;
    }
}
