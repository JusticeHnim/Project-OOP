package TechStore;

import TechStore.DAOs.*;
import TechStore.DAOs.Impl.*;
import TechStore.Models.Customers.Customer;
import TechStore.Models.Customers.RegularCustomer;
import TechStore.Models.Customers.VipCustomer;
import TechStore.Models.Employees.Employee;
import TechStore.Models.Employees.Manager;
import TechStore.Models.Employees.Salesman;
import TechStore.Models.Orders.Order;
import TechStore.Models.Orders.OrderStatus;
import TechStore.Models.Products.*;
import TechStore.Models.Stores.Store;
import TechStore.Services.StoreService;

import java.time.LocalDate;
import java.util.*;
import java.util.Scanner;

/*
 * ĐỒ ÁN: HỆ THỐNG QUẢN LÝ CHUỖI CỬA HÀNG TECH STORE
 * Phần Hoàng Trọng: 10 câu truy vấn chẵn (2, 4, ..., 20) viết bằng Java Lambda / Stream
 * Cấu trúc:
 *   - Model: Product, Customer, Employee, Order, OrderItem (+ Store, Category, các lớp con)
 *   - DAO  : interface trong TechStore.DAOs, cài đặt lưu bộ nhớ trong TechStore.DAOs.Impl
 *   - StoreService: chứa hàm nghiệp vụ (thêm dữ liệu, chốt/giao/hủy đơn, sự kiện) + 10 hàm truy vấn req02..req20
 *   - Main : tạo đối tượng, đưa vào qua service, menu M / 1-20 / A gọi hàm truy vấn của service
 * Dữ liệu: 12 sản phẩm, 8 khách hàng, 4 nhân viên, 15 đơn hàng, 31 chi tiết đơn hàng
 */
public class Main {
    public static void main(String[] args) {

        StoreDao storeDao = new StoreDaoInMemoryImpl();
        ProductDao productDao = new ProductDaoInMemoryImpl();
        CustomerDao customerDao = new CustomerDaoInMemoryImpl();
        EmployeeDao employeeDao = new EmployeeDaoInMemoryImpl();
        OrderDao orderDao = new OrderDaoInMemoryImpl();
        StoreService service = new StoreService(storeDao, productDao, customerDao, employeeDao, orderDao);
        service.addOrderListen(event -> {
            Order dH = event.getOrder();
            System.out.println("Sự kiện -> Đơn hàng: " + dH.getOrderId() + " đã chốt ! Đang cập nhật kho hàng và tiền hoa hồng: "
                    + dH.getEmployee().getName());
        });


        Store s1 = new Store("S01", "Tech Store Quận 1", "12 Lê Lợi, Quận 1, TP.HCM");
        Store s2 = new Store("S02", "Tech Store Thủ Đức", "1 Võ Văn Ngân, Thủ Đức, TP.HCM");
        service.addStore(s1); service.addStore(s2);


        Product p1 = new Laptop("P01", "LAPTOP", "Laptop Dell XPS", 1500, 15);
        Product p2 = new Laptop("P02", "LAPTOP", "MacBook Air M3", 1200, 5);
        Product p3 = new SmartPhone("P03", "SMARTPHONE", "iPhone 15 Pro", 1000, 8);
        Product p4 = new SmartPhone("P04", "SMARTPHONE", "Galaxy S24 Ultra", 1100, 20);
        Product p5 = new Tablet("P05", "TABLET", "iPad Pro M4", 900, 12);
        Product p6 = new Accessory("P06", "ACCESSORY", "AirPods Pro 2", 250, 30);
        Product p7 = new Accessory("P07", "ACCESSORY", "Sony WH1000XM5", 350, 4);
        Product p8 = new Accessory("P08", "ACCESSORY", "Apple Watch S9", 400, 15);
        Product p9 = new Accessory("P09", "ACCESSORY", "Galaxy Watch 6", 300, 25);
        Product p10 = new Accessory("P10", "ACCESSORY", "Chuột Logitech MX", 100, 50);
        Product p11 = new Accessory("P11", "ACCESSORY", "Bàn phím Keychron K2", 120, 7);
        Product p12 = new Tablet("P12", "TABLET", "Xiaomi Pad 6", 450, 9);
        service.addProduct(p1); service.addProduct(p2); service.addProduct(p3); service.addProduct(p4);
        service.addProduct(p5); service.addProduct(p6); service.addProduct(p7); service.addProduct(p8);
        service.addProduct(p9); service.addProduct(p10); service.addProduct(p11); service.addProduct(p12);


        Customer c1 = new VipCustomer("C01", "trần   văn a", "5/3/2003", "12 Lê Lợi, Quận 1, TP.HCM", "0847169299", "A10@gmail.com");
        Customer c2 = new RegularCustomer("C02", "NGUYỄN THỊ B", "17/8/2004", "45 Nguyễn Trãi, Quận 5, TP HCM", "0928471637", "B456@yahoo.com");
        Customer c3 = new RegularCustomer("C03", "lê văn c", "1/12/2002", "20 Trần Phú, Hà Nội", "0938461526", "C123@gmail.com");
        Customer c4 = new VipCustomer("C04", "phạm minh d", "9/9/2001", "8 Võ Văn Ngân, Thủ Đức, Hồ Chí Minh", "0912345678", "D789@gmail.com");
        Customer c5 = new RegularCustomer("C05", "hoàng thị e", "25/4/2003", "3 Bạch Đằng, Đà Nẵng", "0987654321", "E55@gmail.com");
        Customer c6 = new RegularCustomer("C06", "võ quốc f", "30/1/2000", "99 Cách Mạng Tháng 8, Quận 3, HCM", "0901122334", "F66@gmail.com");
        Customer c7 = new VipCustomer("C07", "đặng thu g", "14/2/2004", "7 Hùng Vương, Huế", "0977889900", "G77@gmail.com");       // chưa mua gì
        Customer c8 = new RegularCustomer("C08", "bùi anh h", "3/7/2005", "15 Lý Thường Kiệt, Cần Thơ", "0966554433", "H88@gmail.com"); // chưa mua gì
        for (Customer kh : Arrays.asList(c1, c2, c3, c4, c5, c6, c7, c8)) {
            service.addCustomer(kh);
        }


        Employee e0 = new Manager("M01", "quản lý một", "S01");
        Employee e1 = new Salesman("E01", "nhân viên sale một", "S01", "M01");
        Employee e2 = new Salesman("E02", "nhân viên sale hai", "S01", "M01");
        Employee e3 = new Salesman("E03", "nhân viên sale ba", "S02", "M01");
        for (Employee nv : Arrays.asList(e0, e1, e2, e3)) {
            service.addEmployee(nv);
        }


        Order o1 = new Order("1001", LocalDate.of(2026, 1, 15), OrderStatus.PENDING, c1, e1, s1, new ArrayList<>());
        o1.themSanPham(p1, 2); o1.themSanPham(p3, 1);
        Order o2 = new Order("1002", LocalDate.of(2026, 2, 20), OrderStatus.PENDING, c1, e2, s1, new ArrayList<>());
        o2.themSanPham(p5, 1); o2.themSanPham(p6, 2);
        Order o3 = new Order("1003", LocalDate.of(2026, 1, 10), OrderStatus.PENDING, c2, e1, s1, new ArrayList<>());
        o3.themSanPham(p2, 1); o3.themSanPham(p4, 1); o3.themSanPham(p6, 1);
        Order o4 = new Order("1004", LocalDate.of(2026, 3, 5), OrderStatus.PENDING, c2, e2, s1, new ArrayList<>());
        o4.themSanPham(p7, 2); o4.themSanPham(p8, 1);
        Order o5 = new Order("1005", LocalDate.of(2026, 2, 3), OrderStatus.PENDING, c3, e3, s2, new ArrayList<>());
        o5.themSanPham(p4, 1); o5.themSanPham(p10, 3);
        Order o6 = new Order("1006", LocalDate.of(2026, 2, 14), OrderStatus.PENDING, c4, e1, s1, new ArrayList<>());
        o6.themSanPham(p3, 2); o6.themSanPham(p6, 1);
        Order o7 = new Order("1007", LocalDate.of(2026, 2, 25), OrderStatus.PENDING, c5, e0, s1, new ArrayList<>());
        o7.themSanPham(p11, 1); o7.themSanPham(p9, 1);
        Order o8 = new Order("1008", LocalDate.of(2026, 3, 12), OrderStatus.PENDING, c3, e3, s2, new ArrayList<>());
        o8.themSanPham(p1, 1); o8.themSanPham(p10, 2);
        Order o9 = new Order("1009", LocalDate.of(2026, 3, 18), OrderStatus.PENDING, c6, e2, s1, new ArrayList<>());
        o9.themSanPham(p5, 1); o9.themSanPham(p8, 1);
        Order o10 = new Order("1010", LocalDate.of(2026, 4, 2), OrderStatus.PENDING, c4, e1, s1, new ArrayList<>());
        o10.themSanPham(p2, 1); o10.themSanPham(p7, 1);
        Order o11 = new Order("1011", LocalDate.of(2026, 4, 10), OrderStatus.PENDING, c1, e3, s2, new ArrayList<>());
        o11.themSanPham(p4, 2); o11.themSanPham(p9, 1);
        Order o12 = new Order("1012", LocalDate.of(2026, 4, 22), OrderStatus.PENDING, c5, e2, s1, new ArrayList<>());
        o12.themSanPham(p12, 1); o12.themSanPham(p6, 1);
        Order o13 = new Order("1013", LocalDate.of(2026, 5, 5), OrderStatus.PENDING, c6, e1, s1, new ArrayList<>());
        o13.themSanPham(p3, 1); o13.themSanPham(p10, 1);
        Order o14 = new Order("1014", LocalDate.of(2026, 5, 16), OrderStatus.PENDING, c2, e3, s2, new ArrayList<>());
        o14.themSanPham(p1, 1); o14.themSanPham(p8, 2);
        Order o15 = new Order("1015", LocalDate.of(2026, 5, 28), OrderStatus.PENDING, c4, e0, s1, new ArrayList<>());
        o15.themSanPham(p12, 2); o15.themSanPham(p11, 1);
        for (Order dh : Arrays.asList(o1, o2, o3, o4, o5, o6, o7, o8, o9, o10, o11, o12, o13, o14, o15)) {
            service.addOrder(dh);
        }


        System.out.println("--------------------------------");
        System.out.println("Chốt đơn hàng:");
        for (Order dh : Arrays.asList(o1, o2, o3, o4, o5, o6, o8, o10, o11, o13)) {
            service.chotDonHang(dh);
        }
        service.giaoHang(o9); service.giaoHang(o14);
        service.huyDon(o7);   service.huyDon(o15);


        List<Product> listProduct = productDao.getAll();
        List<Customer> listCustomer = customerDao.getAll();
        List<Employee> listEmployee = employeeDao.getAll();
        List<Order> listOrder = orderDao.getAll();
        System.out.println("Dữ liệu: " + listProduct.size() + " sản phẩm, " + listCustomer.size() + " khách hàng, "
                + listEmployee.size() + " nhân viên, " + listOrder.size() + " đơn hàng, "
                + listOrder.stream().mapToInt(dh -> dh.getItems().size()).sum() + " chi tiết đơn hàng");

        service.refreshData();

        String[] danhSachCau = {
                "Hiển thị danh sách tất cả sản phẩm, sắp xếp theo mã sản phẩm tăng dần",
                "Lọc laptop theo khoảng giá, sắp xếp giảm dần",
                "Liệt kê các sản phẩm cần nhập thêm hàng có số lượng tồn kho dưới 10",
                "Tìm khách hàng ở TP.HCM",
                "Lấy danh sách các danh mục sản phẩm duy nhất, loại bỏ trùng lặp",
                "Lọc đơn hoàn thành trong tháng 02/2026",
                "Lấy thông tin đơn hàng gồm mã đơn, ngày đặt, kèm tên khách hàng và tên nhân viên phụ trách",
                "Xem chi tiết và thành tiền đơn 1001",
                "Tính tổng giá trị thanh toán của từng đơn hàng dựa trên chi tiết sản phẩm (Khách VIP tự động giảm 10%)",
                "Tính tổng doanh thu đơn hoàn thành",
                "Thống kê tổng doanh thu theo từng tháng trong năm",
                "Tìm 3 sản phẩm bán nhiều nhất",
                "Tổng hợp doanh thu theo từng khách hàng, bao gồm cả những khách hàng chưa từng phát sinh giao dịch:",
                "Tìm khách chưa từng đặt hàng",
                "Tìm các mặt hàng chưa từng được bán thành công trong bất kỳ đơn hàng hoàn thành nào",
                "Thống kê số đơn và doanh thu từng nhân viên",
                "Lọc danh sách các khách hàng thân thiết có từ 2 đơn hàng hoàn thành trở lên",
                "LEFT JOIN khách hàng với đơn hàng",
                "Phân trang danh mục sản phẩm (mỗi trang có 5 sản phẩm)",
                "Tìm đơn có giá trị trên trung bình"
        };
        Scanner sc = new Scanner(System.in);
        while (true) {
            System.out.print("\nNhập lựa chọn (M: menu, 1-20: chạy câu, A: chạy tất cả 20 câu, 0: thoát): ");
            if (!sc.hasNextLine()) break;
            String chon = sc.nextLine().trim();
            if (chon.equals("0")) break;

            if (chon.equalsIgnoreCase("M")) {
                System.out.println("================ MENU 20 CÂU TRUY VẤN ================");
                for (int i = 0; i < danhSachCau.length; i++) {
                    System.out.printf("%2d. %s%n", i + 1, danhSachCau[i]);
                }
                System.out.println(" A. Chạy tất cả 20 câu truy vấn");
                continue;
            }


            List<Integer> cacCau = new ArrayList<>();
            if (chon.equalsIgnoreCase("A")) {
                for (int i = 1; i <= 20; i++) cacCau.add(i);
            } else {
                try {
                    cacCau.add(Integer.parseInt(chon));
                } catch (NumberFormatException ex) {
                    System.out.println("Lựa chọn không hợp lệ!");
                    continue;
                }
            }

            for (int cau : cacCau) {
                if (cau < 1 || cau > 20) {
                    System.out.println("Chỉ có câu 1 - 20!");
                    continue;
                }
                try {
                    System.out.println("--------------------------------");
                    switch (cau) {
                        case 1:
                            System.out.println("\n[Yêu cầu 1] Hiển thị danh sách tất cả sản phẩm, sắp xếp theo mã sản phẩm tăng dần:");
                            service.req01_getProductsSortedById().forEach(System.out::println);
                            break;
                        case 2:
                            System.out.println("[Yêu cầu 2]: Lọc laptop theo khoảng giá, sắp xếp giảm dần");
                            service.req02_printLaptopsByPriceRange(1000, 2000);
                            break;
                        case 3:
                            System.out.println("\n[Yêu cầu 3] Liệt kê các sản phẩm cần nhập thêm hàng có số lượng tồn kho dưới 10:");
                            service.req03_getProductsToRestock().forEach(System.out::println);
                            break;
                        case 4:
                            System.out.println("[Yêu cầu 4]: Danh sách khách hàng ở Tp Hồ Chí Minh");
                            service.req04_printCustomersInHCM();
                            break;
                        case 5:
                            System.out.println("\n[Yêu cầu 5] Lấy danh sách các danh mục sản phẩm duy nhất, loại bỏ trùng lặp:");
                            service.req05_getUniqueCategories().forEach(c -> System.out.println("- " + c));
                            break;
                        case 6:
                            System.out.println("[Yêu cầu 6]: Lọc đơn hoàn thành trong tháng 02/2026");
                            service.req06_printCompletedOrdersInFeb2026();
                            break;
                        case 7:
                            System.out.println("\n[Yêu cầu 7] Lấy thông tin đơn hàng gồm mã đơn, ngày đặt, kèm tên khách hàng và tên nhân viên phụ trách:");
                            service.req07_printOrdersWithNames();
                            break;
                        case 8:
                            System.out.println("[Yêu cầu 8]: Xem chi tiết và thành tiền đơn 1001");
                            service.req08_printOrderDetail("1001");
                            break;
                        case 9:
                            System.out.println("\n[Yêu cầu 9] Tính tổng giá trị thanh toán của từng đơn hàng dựa trên chi tiết sản phẩm:");
                            service.req09_printTotalPerOrder();
                            break;
                        case 10:
                            System.out.println("[Yêu cầu 10] Tổng doanh thu đơn hàng đã hoàn thành");
                            service.req10_printTotalRevenue();
                            break;
                        case 11:
                            System.out.println("\n[Yêu cầu 11] Thống kê tổng doanh thu theo từng tháng trong năm:");
                            service.req11_getRevenueByMonth().forEach((thang, dt) ->
                                    System.out.printf("- Tháng %d: $%.2f\n", thang, dt));
                            break;
                        case 12:
                            System.out.println("[Yêu cầu 12] 3 sản phẩm đã bán nhiều nhất");
                            service.req12_printTop3BestSellers();
                            break;
                        case 13:
                            System.out.println("\n[Yêu cầu 13] Tổng hợp doanh thu theo từng khách hàng, bao gồm cả những khách hàng chưa từng phát sinh giao dịch:");
                            service.req13_getRevenueByCustomer().forEach((maKhach, dt) ->
                                    System.out.printf("- Khách hàng %s: $%.2f\n", maKhach, dt));
                            break;
                        case 14:
                            System.out.println("[Yêu cầu 14] Tìm khách hàng chưa đặt hàng");
                            service.req14_printCustomersWithoutOrders();
                            break;
                        case 15:
                            System.out.println("\n[Yêu cầu 15] Tìm các mặt hàng chưa từng được bán thành công trong bất kỳ đơn hàng hoàn thành nào:");
                            service.req15_getUnsoldProducts().forEach(System.out::println);
                            break;
                        case 16:
                            System.out.println("[Yêu cầu 16] Thống kê số đơn hàng và doanh thu từng nhân viên");
                            service.req16_printEmployeeStatistics();
                            break;
                        case 17:
                            System.out.println("\n[Yêu cầu 17] Lọc danh sách các khách hàng thân thiết có từ 2 đơn hàng hoàn thành trở lên:");
                            service.req17_getLoyalCustomers().forEach(c -> System.out.println("- " + c.getName()));
                            break;
                        case 18:
                            System.out.println("[Yêu cầu 18] Left join khách hàng với đơn hàng");
                            service.req18_printCustomerOrderLeftJoin();
                            break;
                        case 19:
                            System.out.println("\n[Yêu cầu 19] Phân trang danh mục sản phẩm: lấy dữ liệu ở trang tùy ý với kích thước 5 sản phẩm mỗi trang");
                            System.out.print(">> Nhập số của trang bạn muốn xem: ");
                            try {
                                int page = Integer.parseInt(sc.nextLine().trim());
                                List<Product> pagedProducts = service.req19_getProductsByPage(page);
                                if (pagedProducts.isEmpty()) {
                                    System.out.println("Thông báo: Trang trống!");
                                } else {
                                    pagedProducts.forEach(System.out::println);
                                }
                            } catch (Exception e) {
                                System.out.println("Lỗi: Số trang không hợp lệ!");
                            }
                            break;
                        case 20:
                            System.out.println("[Yêu cầu 20]: Tìm đơn có giá trị trên trung bình");
                            service.req20_printOrdersAboveAverage();
                            break;
                        default:
                            System.out.println("Câu " + cau + ": " + danhSachCau[cau - 1]);
                    }
                } catch (Exception ex) {
                    System.out.println("Lỗi: " + ex.getMessage());
                }
            }
        }
        System.out.println("Kết thúc chương trình.");
    }
}
