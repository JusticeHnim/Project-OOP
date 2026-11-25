package TechStore.Services;

import TechStore.DAOs.*;
import TechStore.Models.Customers.Customer;
import TechStore.Models.Employees.Employee;
import TechStore.Models.Employees.Manager;
import TechStore.Models.Orders.Order;
import TechStore.Events.OrderEvent;
import TechStore.Models.Orders.OrderItem;
import TechStore.Models.Orders.OrderStatus;
import TechStore.Models.Products.Laptop;
import TechStore.Models.Products.Product;
import TechStore.Models.Stores.Store;
import TechStore.Events.OrderListener;

import java.util.*;
import java.util.stream.Collectors;

public class StoreService {
    private final StoreDao storeDao;
    private final ProductDao productDao;
    private final CustomerDao customerDao;
    private final EmployeeDao employeeDao;
    private final OrderDao orderDao;
    private final List<OrderListener> orderListener = new ArrayList<>();
    private volatile Map<String, Product> products;
    private volatile List<Order> orders;
    private volatile Map<String, Customer> customers;


    public StoreService(StoreDao storeDao, ProductDao productDao, CustomerDao customerDao,
                        EmployeeDao employeeDao, OrderDao orderDao) {
        this.storeDao = storeDao;
        this.productDao = productDao;
        this.customerDao = customerDao;
        this.employeeDao = employeeDao;
        this.orderDao = orderDao;
    }

    public void refreshData() {
        this.products = this.productDao.getMap();
        this.orders = this.orderDao.getAll();
        this.customers = this.customerDao.getMap();
    }


    public void addStore(Store ch) { storeDao.add(ch); }
    public void addProduct(Product sp) { productDao.add(sp); }
    public void addCustomer(Customer kh) {
        kh.chuaHoaNgaySinh();
        kh.chuanHoaTen();
        customerDao.add(kh);
    }
    public void addEmployee(Employee nv) {
        nv.chuanHoaTen();
        employeeDao.add(nv);
    }
    public void addOrder(Order dh) { orderDao.add(dh); }

    public void addOrderListen (OrderListener x){
       orderListener.add(x);
    }
    protected void fireOrderCompleEvent(OrderEvent x){
        for (OrderListener k : orderListener){
            k.onOrderCompleted(x);
        }
    }

    public void chotDonHang(Order x){
        x.setStatus(OrderStatus.COMPLETED);
        OrderEvent event = new OrderEvent(this, x);
        fireOrderCompleEvent(event);
    }
    public void giaoHang(Order x){
        x.setStatus(OrderStatus.SHIPPING);
    }
    public void huyDon(Order x){
        x.setStatus(OrderStatus.CANCELLED);
    }


    /*  Câu 1: Lấy danh sách tất cả sản phẩm được sắp xếp tăng dần theo ID
     *  Lời giải:
     *    B1. products.values().stream(): Tạo Stream từ danh sách tất cả các sản phẩm
     *    B2. sorted(Comparator.comparing(Product::getId)): Sắp xếp các sản phẩm tăng dần theo thuộc tính ID
     *    B3. collect(Collectors.toList()): Thu thập các sản phẩm đã sắp xếp vào một List
     *  SQL tương đương:
     *    SELECT * FROM Product
     *    ORDER BY id ASC;
     */
    public List<Product> req01_getProductsSortedById() {
        return products.values().stream()
                .sorted(Comparator.comparing(Product::getId))
                .collect(Collectors.toList());
    }

    /*  Câu 2: Lọc laptop theo khoảng giá, sắp xếp giảm dần
     *  Lời giải:
     *    B1. filter(sp instanceof Laptop): chỉ giữ sản phẩm là Laptop
     *    B2. filter(giá trong [GIA_TU, GIA_DEN])
     *    B3. sorted(theo giá).reversed(): sắp xếp giá giảm dần
     *  SQL tương đương:
     *    SELECT * FROM Product
     *    WHERE category = 'LAPTOP' AND price BETWEEN 1000 AND 2000
     *    ORDER BY price DESC;
     */
    public void req02_printLaptopsByPriceRange(double res1, double res2) {
        List<Product> listProduct = productDao.getAll();
        System.out.println("Khoảng giá: " + res1 + " - " + res2);
        listProduct.stream()
                .filter(sp -> sp instanceof Laptop)
                .filter(sp -> sp.getPrice() >= res1 && sp.getPrice() <= res2)
                .sorted(Comparator.comparingDouble(Product::getPrice).reversed())
                .forEach(System.out::println);
    }

    /*  Câu 3: Lấy danh sách các sản phẩm cần nhập thêm hàng (số lượng tồn kho < 10)
     *  Lời giải:
     *    B1. products.values().stream(): Tạo Stream từ danh sách tất cả các sản phẩm
     *    B2. filter(p -> p.getStock() < 10): Lọc giữ lại các sản phẩm có số lượng tồn kho (stock) nhỏ hơn 10
     *    B3. collect(Collectors.toList()): Thu thập các sản phẩm thỏa điều kiện vào một List
     *  SQL tương đương:
     *    SELECT * FROM Product
     *    WHERE stock < 10;
     */
    public List<Product> req03_getProductsToRestock() {
        return products.values().stream()
                .filter(p -> p.getStock() < 10)
                .collect(Collectors.toList());
    }

    /*  Câu 4: Danh sách khách hàng ở Tp Hồ Chí Minh
     *  Lời giải:
     *    B1. Đưa địa chỉ về chữ thường để so sánh không phân biệt hoa/thường
     *    B2. filter: địa chỉ chứa "hồ chí minh" hoặc "hcm"
     *    B3. forEach: viết hoa chữ cái đầu mỗi từ của địa chỉ rồi in ra
     *  SQL tương đương:
     *    SELECT customerId, name, address FROM Customer
     *    WHERE LOWER(address) LIKE '%hồ chí minh%' OR LOWER(address) LIKE '%hcm%';
     */
    public void req04_printCustomersInHCM() {
        List<Customer> listCustomer = customerDao.getAll();
        listCustomer.stream()
                .filter(kh -> {
                    String dc = kh.getAddress().toLowerCase();
                    return dc.contains("hồ chí minh") || dc.contains("hcm");
                })
                .forEach(kh -> {
                    String[] a = kh.getAddress().toLowerCase().trim().split("\\s+");
                    String res = "";
                    for (String x : a) {
                        res += Character.toUpperCase(x.charAt(0));
                        for (int i = 1; i < x.length(); i++) {
                            res += x.charAt(i);
                        }
                        res += " ";
                    }
                    res = res.trim();
                    System.out.println("Mã KH: " + kh.getId() + " Tên: " + kh.getName() + " Địa chỉ: " + res);
                });
    }

    /*  Câu 5: Lấy danh sách các danh mục sản phẩm duy nhất (không trùng lặp)
     *  Lời giải:
     *    B1. products.values().stream(): Tạo Stream từ các sản phẩm
     *    B2. map(Product::getCategory): Ánh xát từ đối tượng Product sang Tên danh mục (Category)
     *    B3. distinct(): Loạt bỏ các danh mục trùng lặp, chỉ giữ lại các giá trị duy nhất
     *    B4. collect(Collectors.toList()): Thu thập danh sách các danh mục vào một List
     *  SQL tương đương:
     *    SELECT DISTINCT category FROM Product;
     */
    public List<String> req05_getUniqueCategories() {
        return products.values().stream()
                .map(Product::getCategory)
                .distinct()
                .collect(Collectors.toList());
    }

    /*  Câu 6: Lọc đơn hoàn thành trong tháng 02/2026
     *  Lời giải:
     *    B1. filter(status == COMPLETED): bỏ đơn đang giao, chờ xử lý, đã hủy
     *    B2. filter(tháng == 2 và năm == 2026) dựa trên LocalDate
     *  SQL tương đương:
     *    SELECT * FROM [Order]
     *    WHERE status = 'COMPLETED' AND MONTH(orderDate) = 2 AND YEAR(orderDate) = 2026;
     */
    public void req06_printCompletedOrdersInFeb2026() {
        List<Order> listOrder = orderDao.getAll();
        listOrder.stream()
                .filter(dh -> dh.getStatus() == OrderStatus.COMPLETED)
                .filter(dh -> dh.getDate().getMonthValue() == 2 && dh.getDate().getYear() == 2026)
                .forEach(System.out::println);
    }

    /*  Câu 7: In ra thông tin chi tiết của tất cả các đơn hàng
     *  Lời giải:
     *    B1. orders.forEach(System.out::println): Duyệt qua từng đơn hàng trong danh sách orders và in ra màn hình bằng phương thức toString() của Order
     *  SQL tương đương:
     *    SELECT * FROM Orders;
     */
    public void req07_printOrdersWithNames() {
        orders.forEach(System.out::println);
    }

    /*  Câu 8: Xem chi tiết và thành tiền đơn 1001
     *  Lời giải:
     *    B1. filter(mã đơn == "1001") rồi findFirst(): lấy đơn đầu tiên khớp (Optional)
     *    B2. ifPresentOrElse: có đơn thì in từng chi tiết + tổng tiền, kh có thì in "Lỗi -1"
     *    Thành tiền mỗi dòng = price * quantity (getSubTotal),
     *    tổng tiền đã trừ chiết khấu nếu là khách VIP (getTongTien)
     *  SQL tương đương:
     *    SELECT p.name, oi.quantity, p.price * oi.quantity AS subTotal
     *    FROM OrderItem oi JOIN Product p ON oi.productId = p.productId
     *    WHERE oi.orderId = '1001';
     */
    public void req08_printOrderDetail(String tmp) {
        List<Order> listOrder = orderDao.getAll();
        listOrder.stream()
                .filter(dh -> dh.getOrderId().equalsIgnoreCase(tmp))
                .findFirst()
                .ifPresentOrElse(
                        dh -> {
                            System.out.println("Mã đơn: " + dh.getOrderId() + " Khách hàng: " + dh.getCustomer().getName());
                            dh.getItems().forEach(item -> System.out.println("- " + item));
                            System.out.println("Tổng tiền: " + dh.getTotalPrice());
                        },
                        () -> System.out.println("Lỗi -1")
                );
    }

    /*  Câu 9: In ra mã đơn hàng và tổng tiền tương ứng của từng đơn hàng
     *  Lời giải:
     *    B1. orders.forEach(...): Duyệt qua từng đơn hàng trong danh sách orders
     *    B2. Định dạng chuỗi in ra: In mã đơn hàng (orderId) và tổng giá trị đơn hàng (totalPrice) hiển thị làm tròn 2 chữ số thập phân
     *  SQL tương đương:
     *    SELECT order_id, total_price FROM Orders;
     */
    public void req09_printTotalPerOrder() {
        orders.forEach(o -> System.out.printf("Đơn %s: $%.2f\n",
                o.getOrderId(), o.getTotalPrice()));
    }

    /*  Câu 10: Tổng doanh thu đơn hàng đã hoàn thành
     *  Lời giải:
     *    B1. filter(status == COMPLETED)
     *    B2. mapToDouble(getTongTien): đổi mỗi đơn thành số tiền
     *    B3. sum(): cộng tất cả lại
     *  SQL tương đương:
     *    SELECT SUM(totalPrice) FROM [Order] WHERE status = 'COMPLETED';
     */
    public void req10_printTotalRevenue() {
        List<Order> listOrder = orderDao.getAll();
        double res = listOrder.stream()
                .filter(dh -> dh.getStatus() == OrderStatus.COMPLETED)
                .mapToDouble(Order::getTotalPrice)
                .sum();
        System.out.println("Tổng doanh thu: " + res);
    }

    /*  Câu 11: Tính tổng doanh thu theo từng tháng (chỉ tính các đơn hàng đã hoàn thành)
     *  Lời giải:
     *    B1. orders.stream(): Tạo Stream từ danh sách đơn hàng
     *    B2. filter(Order::isCompleted): Chỉ giữ lại các đơn hàng đã hoàn thành
     *    B3. collect(Collectors.groupingBy(...)): Nhóm các đơn hàng theo Tháng (getMonthValue()) và tính tổng doanh thu (summingDouble) cho từng tháng
     *  SQL tương đương:
     *    SELECT EXTRACT(MONTH FROM order_date) AS month, SUM(total_price) AS revenue
     *    FROM Orders
     *    WHERE status = 'COMPLETED'
     *    GROUP BY EXTRACT(MONTH FROM order_date);
     */
    public Map<Integer, Double> req11_getRevenueByMonth() {
        return orders.stream()
                .filter(Order::isCompleted)
                .collect(Collectors.groupingBy(
                        order -> order.getDate().getMonthValue(),
                        Collectors.summingDouble(Order::getTotalPrice)
                ));
    }

    /*  Câu 12: 3 sản phẩm đã bán nhiều nhất
     *  Lời giải:
     *    B1. filter(status == COMPLETED): chỉ tính đơn đã bán thành công
     *    B2. flatMap: "trải phẳng" danh sách chi tiết của tất cả đơn thành 1 luồng OrderItem
     *    B3. groupingBy(product) + summingInt(quantity): cộng số lượng theo từng sản phẩm
     *    B4. sắp xếp số lượng giảm dần, limit(3) lấy 3 sản phẩm đầu
     *  SQL tương đương:
     *    SELECT TOP 3 p.name, SUM(oi.quantity) AS daBan
     *    FROM OrderItem oi
     *    JOIN [Order] o ON oi.orderId = o.orderId
     *    JOIN Product p ON oi.productId = p.productId
     *    WHERE o.status = 'COMPLETED'
     *    GROUP BY p.name
     *    ORDER BY daBan DESC;
     */
    public void req12_printTop3BestSellers() {
        List<Order> listOrder = orderDao.getAll();
        Map<Product, Integer> map = listOrder.stream()
                .filter(dh -> dh.getStatus() == OrderStatus.COMPLETED)
                .flatMap(dh -> dh.getItems().stream())
                .collect(Collectors.groupingBy(
                        OrderItem::getProduct,
                        Collectors.summingInt(OrderItem::getQuantity)
                ));
        map.entrySet().stream()
                .sorted((x, y) -> y.getValue().compareTo(x.getValue()))
                .limit(3)
                .forEach(entry -> System.out.println(
                        entry.getKey().getName() + " đã bán: " + entry.getValue()
                ));
    }

    /*  Câu 13: Tính tổng doanh thu theo từng khách hàng (bao gồm cả khách hàng chưa mua hàng với doanh thu = 0)
     *  Lời giải:
     *    B1. Lọc đơn hàng đã hoàn thành và tính tổng giá trị theo mã khách hàng (customerId) bằng groupingBy + summingDouble
     *    B2. Duyệt qua tất cả khách hàng (customers.values()), nếu khách hàng nào chưa có trong Map doanh thu thì bổ sung vào với giá trị 0.0 (putIfAbsent)
     *  SQL tương đương:
     *    SELECT c.customer_id, COALESCE(SUM(o.total_price), 0.0) AS revenue
     *    FROM Customer c
     *    LEFT JOIN Orders o ON c.customer_id = o.customer_id AND o.status = 'COMPLETED'
     *    GROUP BY c.customer_id;
     */
    public Map<String, Double> req13_getRevenueByCustomer() {
        Map<String, Double> revenueMap = orders.stream()
                .filter(Order::isCompleted)
                .collect(Collectors.groupingBy(
                        order -> order.getCustomer().getId(),
                        Collectors.summingDouble(Order::getTotalPrice)
                ));

        customers.values().forEach(c -> revenueMap.putIfAbsent(c.getId(), 0.0));
        return revenueMap;
    }

    /*  Câu 14: Tìm khách hàng chưa đặt hàng
     *  Lời giải:
     *    Với mỗi khách hàng, dùng noneMatch kiểm tra trong listOrder
     *    kh có đơn nào mang mã khách đó -> khách chưa từng đặt hàng
     *  SQL tương đương (NOT EXISTS):
     *    SELECT * FROM Customer c
     *    WHERE NOT EXISTS (SELECT 1 FROM [Order] o WHERE o.customerId = c.customerId);
     */
    public void req14_printCustomersWithoutOrders() {
        List<Customer> listCustomer = customerDao.getAll();
        List<Order> listOrder = orderDao.getAll();
        listCustomer.stream()
                .filter(kh -> listOrder.stream()
                        .noneMatch(dh -> dh.getCustomer().getId().equalsIgnoreCase(kh.getId())))
                .forEach(System.out::println);
    }

    /*  Câu 15: Lấy danh sách các sản phẩm chưa từng được bán thành công
     *  Lời giải:
     *    B1. Gom tất cả mã sản phẩm (productId) xuất hiện trong các đơn hàng đã hoàn thành vào một Set (soldProductIds)
     *    B2. Duyệt qua tất cả sản phẩm từ productDao.getAll(), lọc giữ lại các sản phẩm có ID không nằm trong Set soldProductIds
     *    B3. Thu thập danh sách sản phẩm thỏa điều kiện vào một List
     *  SQL tương đương:
     *    SELECT * FROM Product
     *    WHERE id NOT IN (
     *        SELECT oi.product_id
     *        FROM Orders o
     *        JOIN OrderItem oi ON o.order_id = oi.order_id
     *        WHERE o.status = 'COMPLETED'
     *    );
     */
    public List<Product> req15_getUnsoldProducts() {
        Set<String> soldProductIds = orders.stream()
                .filter(Order::isCompleted)
                .flatMap(order -> order.getItems().stream())
                .map(item -> item.getProduct().getId())
                .collect(Collectors.toSet());

        return productDao.getAll().stream()
                .filter(p -> !soldProductIds.contains(p.getId()))
                .collect(Collectors.toList());
    }

    /*  Câu 16: Thống kê số đơn hàng và doanh thu từng nhân viên
     *  Lời giải:
     *    B1. toMap(mã nv): loại nhân viên trùng mã (nếu có thì giữ người cũ)
     *    B2. Với mỗi nhân viên: lọc đơn COMPLETED do nhân viên đó lập
     *  -> count() ra số đơn, mapToDouble(getTongTien).sum() ra doanh thu
     *    Nhân viên kh có đơn vẫn được in với 0 đơn, 0 tiền
     *  SQL tương đương:
     *    SELECT e.employeeId, e.name, COUNT(o.orderId) AS soDon, ISNULL(SUM(o.totalPrice), 0) AS doanhThu
     *    FROM Employee e
     *    LEFT JOIN [Order] o ON o.employeeId = e.employeeId AND o.status = 'COMPLETED'
     *    GROUP BY e.employeeId, e.name;
     */
    public void req16_printEmployeeStatistics() {
        List<Employee> listEmployee = employeeDao.getAll();
        List<Order> listOrder = orderDao.getAll();
        listEmployee.stream()
                .collect(Collectors.toMap(
                        Employee::getEmployeeId,
                        nv -> nv, (nvCu, nvMoi) -> nvCu
                ))
                .values()
                .forEach(nv -> {
                            String vaiTro = (nv instanceof Manager) ? "Manager" : "Sales";
                            long countDh = listOrder.stream()
                                    .filter(dh -> dh.getStatus() == OrderStatus.COMPLETED)
                                    .filter(dh -> dh.getEmployee().getEmployeeId().equalsIgnoreCase(nv.getEmployeeId()))
                                    .count();
                            double tongTien = listOrder.stream()
                                    .filter(dh -> dh.getStatus() == OrderStatus.COMPLETED)
                                    .filter(dh -> dh.getEmployee().getEmployeeId().equalsIgnoreCase(nv.getEmployeeId()))
                                    .mapToDouble(Order::getTotalPrice)
                                    .sum();
                            System.out.println("Mã nv: " + nv.getEmployeeId() + " tên: " + nv.getName() + " Chức vụ: " + vaiTro +
                                    " số đơn: " + countDh + " tổng tiền: " + tongTien);
                        }
                );
    }

    /*  Câu 17: Lấy danh sách các khách hàng thân thiết (đã hoàn thành từ 2 đơn hàng trở lên)
     *  Lời giải:
     *    B1. Lọc các đơn hàng đã hoàn thành (Order::isCompleted)
     *    B2. Nhóm theo khách hàng (Order::getCustomer) và đếm số lượng đơn hàng của từng người (Collectors.counting())
     *    B3. Chuyển sang Stream của EntrySet để lọc ra các khách hàng có số đơn hàng >= 2
     *    B4. Trích xuất đối tượng Customer (Map.Entry::getKey) và thu thập vào List
     *  SQL tương đương:
     *    SELECT c.*
     *    FROM Customer c
     *    JOIN Orders o ON c.customer_id = o.customer_id
     *    WHERE o.status = 'COMPLETED'
     *    GROUP BY c.customer_id
     *    HAVING COUNT(o.order_id) >= 2;
     */
    public List<Customer> req17_getLoyalCustomers() {
        return orders.stream()
                .filter(Order::isCompleted)
                .collect(Collectors.groupingBy(Order::getCustomer, Collectors.counting()))
                .entrySet().stream()
                .filter(entry -> entry.getValue() >= 2)
                .map(Map.Entry::getKey)
                .collect(Collectors.toList());
    }

    /*  Câu 18: Left join khách hàng với đơn hàng
     *  Lời giải:
     *    Duyệt từng khách hàng (bảng bên TRÁI), lọc các đơn của khách đó:
     *    - có đơn: in từng đơn kèm sản phẩm
     *    - kh có đơn: vẫn in khách hàng với "Đơn mua: NULL" -> đúng bản chất LEFT JOIN
     *  SQL tương đương:
     *    SELECT c.customerId, c.name, o.orderId
     *    FROM Customer c LEFT JOIN [Order] o ON c.customerId = o.customerId;
     */
    public void req18_printCustomerOrderLeftJoin() {
        List<Customer> listCustomer = customerDao.getAll();
        List<Order> listOrder = orderDao.getAll();
        listCustomer.forEach(kh -> {
            List<Order> DhOfKh = listOrder.stream()
                    .filter(dh -> dh.getCustomer().getId().equalsIgnoreCase(kh.getId()))
                    .collect(Collectors.toList());
            if (!DhOfKh.isEmpty()) {
                DhOfKh.forEach(dh -> {
                    System.out.println("Khách hàng: " + kh.getName() + " Mã khách hàng: " + kh.getId() + " Mã đơn hàng: " + dh.getOrderId());
                    dh.getItems().forEach(sp -> {
                        System.out.println(" tên sản phẩm: " + sp.getProduct().getName() + " số lượng: " + sp.getQuantity());
                    });
                });
            }
            else{
                System.out.println("Khách hàng: " + kh.getName() + " Mã khách hàng: " + kh.getId() + " Đơn mua: " + "NULL");
            }
        });
    }

    /*  Câu 19: Phân trang danh sách sản phẩm (mỗi trang chứa tối đa 5 sản phẩm)
     *  Lời giải:
     *    B1. Kiểm tra điều kiện trang (page <= 0 thì ném lỗi IllegalArgumentException)
     *    B2. skip((page - 1) * 5): Bỏ qua các sản phẩm của các trang trước đó
     *    B3. limit(5): Giới hạn chỉ lấy tối đa 5 sản phẩm cho trang hiện tại
     *    B4. Thu thập danh sách sản phẩm vào một List
     *  SQL tương đương:
     *    SELECT * FROM Product
     *    LIMIT 5 OFFSET (page - 1) * 5;
     */
    public List<Product> req19_getProductsByPage(int page) {
        if (page <= 0) throw new IllegalArgumentException();
        int limit = 5;
        return products.values().stream()
                .skip((long) (page - 1) * limit)
                .limit(limit)
                .collect(Collectors.toList());
    }

    /*  Câu 20: Tìm đơn có giá trị trên trung bình
     *  Lời giải:
     *    B1. mapToDouble(getTongTien).average(): tính giá trị trung bình của tất cả đơn
     *    orElse(0.0) để tránh lỗi khi danh sách rỗng
     *    B2. filter(tổng tiền > trung bình) rồi in ra
     *  SQL tương đương (truy vấn con):
     *    SELECT orderId, customerId, totalPrice FROM [Order]
     *    WHERE totalPrice > (SELECT AVG(totalPrice) FROM [Order]);
     */
    public void req20_printOrdersAboveAverage() {
        List<Order> listOrder = orderDao.getAll();
        double tmp1 = listOrder.stream()
                .mapToDouble(Order::getTotalPrice)
                .average()
                .orElse(0.0);
        System.out.println("Giá trị trung bình hiện tại: " + tmp1);
        listOrder.stream()
                .filter(dh -> dh.getTotalPrice() > tmp1)
                .forEach(dh -> System.out.println("Đơn hàng: " + dh.getOrderId() + " Khách hàng: " + dh.getCustomer().getName() + " tổng tiền: " + dh.getTotalPrice()));
    }
}
