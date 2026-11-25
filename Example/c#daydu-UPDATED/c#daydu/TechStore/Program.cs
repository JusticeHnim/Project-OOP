using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using TechStore.DAOs;
using TechStore.DAOs.Impl;
using TechStore.Services;
using TechStore.Models.Customers;
using TechStore.Models.Employees;
using TechStore.Models.Orders;
using TechStore.Models.Products;
using TechStore.Models.Stores;

/*
 * ĐỒ ÁN: HỆ THỐNG QUẢN LÝ CHUỖI CỬA HÀNG TECH STORE (bản C# - .NET Framework 4.7)
 * 20 câu truy vấn viết bằng LINQ (query syntax): câu chẵn (2, 4, ..., 20) Hoàng Trọng, câu lẻ (1, 3, ..., 19) thành viên cùng nhóm
 * Cấu trúc:
 *   - Models    : mỗi nhóm lớp 1 namespace riêng (giống package bên Java)
 *                 Models.Products  (Product, Laptop, SmartPhone, Tablet, Accessory)
 *                 Models.Customers (Customer, RegularCustomer, VipCustomer)
 *                 Models.Employees (Employee, Manager, Salesman)
 *                 Models.Orders    (Order, OrderItem, OrderStatus)
 *                 Models.Stores    (Store), Models (Category)
 *   - Interfaces: IDiscountable, IReturnable
 *   - Events    : delegate OrderCompletedHandler + OrderEventArgs
 *   - DAOs      : interface trong TechStore.DAOs, cài đặt lưu bộ nhớ trong TechStore.DAOs.Impl
 *   - Services  : StoreService chứa hàm nghiệp vụ (thêm dữ liệu, chốt/giao/hủy đơn, sự kiện) + 20 hàm truy vấn (req01..req19 câu lẻ, Req02..Req20 câu chẵn)
 *   - Program   : tạo đối tượng, đưa vào qua service, menu M / 1-20 / A gọi hàm truy vấn của service
 * Dữ liệu: 12 sản phẩm, 8 khách hàng, 4 nhân viên, 15 đơn hàng, 31 chi tiết đơn hàng
 */
namespace TechStore
{
    /// <summary>Điểm bắt đầu chương trình: tạo dữ liệu mẫu và hiện menu truy vấn.</summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

           
            IStoreDao storeDao = new StoreDaoInMemoryImpl();          
            IProductDao productDao = new ProductDaoInMemoryImpl();
            ICustomerDao customerDao = new CustomerDaoInMemoryImpl();
            IEmployeeDao employeeDao = new EmployeeDaoInMemoryImpl();
            IOrderDao orderDao = new OrderDaoInMemoryImpl();
            StoreService service = new StoreService(storeDao, productDao, customerDao, employeeDao, orderDao);

            
            service.OrderCompleted += (sender, e) =>
            {
                Order dH = e.Order;
                Console.WriteLine("Sự kiện -> Đơn hàng: " + dH.OrderId + " đã chốt ! Đang cập nhật kho hàng và tiền hoa hồng: "
                                  + dH.Employee.Name);
            };

            
            Store s1 = new Store("S01", "Tech Store Quận 1", "12 Lê Lợi, Quận 1, TP.HCM");
            Store s2 = new Store("S02", "Tech Store Thủ Đức", "1 Võ Văn Ngân, Thủ Đức, TP.HCM");
            service.AddStore(s1); service.AddStore(s2);

            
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
            foreach (Product sp in new List<Product> { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12 })
            {
                service.AddProduct(sp);
            }

            
            Customer c1 = new VipCustomer("C01", "trần   văn a", "5/3/2003", "12 Lê Lợi, Quận 1, TP.HCM", "0847169299", "A10@gmail.com");
            Customer c2 = new RegularCustomer("C02", "NGUYỄN THỊ B", "17/8/2004", "45 Nguyễn Trãi, Quận 5, TP HCM", "0928471637", "B456@yahoo.com");
            Customer c3 = new RegularCustomer("C03", "lê văn c", "1/12/2002", "20 Trần Phú, Hà Nội", "0938461526", "C123@gmail.com");
            Customer c4 = new VipCustomer("C04", "phạm minh d", "9/9/2001", "8 Võ Văn Ngân, Thủ Đức, Hồ Chí Minh", "0912345678", "D789@gmail.com");
            Customer c5 = new RegularCustomer("C05", "hoàng thị e", "25/4/2003", "3 Bạch Đằng, Đà Nẵng", "0987654321", "E55@gmail.com");
            Customer c6 = new RegularCustomer("C06", "võ quốc f", "30/1/2000", "99 Cách Mạng Tháng 8, Quận 3, HCM", "0901122334", "F66@gmail.com");
            Customer c7 = new VipCustomer("C07", "đặng thu g", "14/2/2004", "7 Hùng Vương, Huế", "0977889900", "G77@gmail.com");       
            Customer c8 = new RegularCustomer("C08", "bùi anh h", "3/7/2005", "15 Lý Thường Kiệt, Cần Thơ", "0966554433", "H88@gmail.com"); 
            foreach (Customer kh in new List<Customer> { c1, c2, c3, c4, c5, c6, c7, c8 })
            {
                service.AddCustomer(kh);     
            }

            
            Employee e0 = new Manager("M01", "quản lý một", "S01");
            Employee e1 = new Salesman("E01", "nhân viên sale một", "S01", "M01");
            Employee e2 = new Salesman("E02", "nhân viên sale hai", "S01", "M01");
            Employee e3 = new Salesman("E03", "nhân viên sale ba", "S02", "M01");
            foreach (Employee nv in new List<Employee> { e0, e1, e2, e3 })
            {
                service.AddEmployee(nv);     
            }

            
            Order o1 = new Order("1001", new DateTime(2026, 1, 15), OrderStatus.Pending, c1, e1, s1, new List<OrderItem>());
            o1.ThemSanPham(p1, 2); o1.ThemSanPham(p3, 1);
            Order o2 = new Order("1002", new DateTime(2026, 2, 20), OrderStatus.Pending, c1, e2, s1, new List<OrderItem>());
            o2.ThemSanPham(p5, 1); o2.ThemSanPham(p6, 2);
            Order o3 = new Order("1003", new DateTime(2026, 1, 10), OrderStatus.Pending, c2, e1, s1, new List<OrderItem>());
            o3.ThemSanPham(p2, 1); o3.ThemSanPham(p4, 1); o3.ThemSanPham(p6, 1);
            Order o4 = new Order("1004", new DateTime(2026, 3, 5), OrderStatus.Pending, c2, e2, s1, new List<OrderItem>());
            o4.ThemSanPham(p7, 2); o4.ThemSanPham(p8, 1);
            Order o5 = new Order("1005", new DateTime(2026, 2, 3), OrderStatus.Pending, c3, e3, s2, new List<OrderItem>());
            o5.ThemSanPham(p4, 1); o5.ThemSanPham(p10, 3);
            Order o6 = new Order("1006", new DateTime(2026, 2, 14), OrderStatus.Pending, c4, e1, s1, new List<OrderItem>());
            o6.ThemSanPham(p3, 2); o6.ThemSanPham(p6, 1);
            Order o7 = new Order("1007", new DateTime(2026, 2, 25), OrderStatus.Pending, c5, e0, s1, new List<OrderItem>());
            o7.ThemSanPham(p11, 1); o7.ThemSanPham(p9, 1);
            Order o8 = new Order("1008", new DateTime(2026, 3, 12), OrderStatus.Pending, c3, e3, s2, new List<OrderItem>());
            o8.ThemSanPham(p1, 1); o8.ThemSanPham(p10, 2);
            Order o9 = new Order("1009", new DateTime(2026, 3, 18), OrderStatus.Pending, c6, e2, s1, new List<OrderItem>());
            o9.ThemSanPham(p5, 1); o9.ThemSanPham(p8, 1);
            Order o10 = new Order("1010", new DateTime(2026, 4, 2), OrderStatus.Pending, c4, e1, s1, new List<OrderItem>());
            o10.ThemSanPham(p2, 1); o10.ThemSanPham(p7, 1);
            Order o11 = new Order("1011", new DateTime(2026, 4, 10), OrderStatus.Pending, c1, e3, s2, new List<OrderItem>());
            o11.ThemSanPham(p4, 2); o11.ThemSanPham(p9, 1);
            Order o12 = new Order("1012", new DateTime(2026, 4, 22), OrderStatus.Pending, c5, e2, s1, new List<OrderItem>());
            o12.ThemSanPham(p12, 1); o12.ThemSanPham(p6, 1);
            Order o13 = new Order("1013", new DateTime(2026, 5, 5), OrderStatus.Pending, c6, e1, s1, new List<OrderItem>());
            o13.ThemSanPham(p3, 1); o13.ThemSanPham(p10, 1);
            Order o14 = new Order("1014", new DateTime(2026, 5, 16), OrderStatus.Pending, c2, e3, s2, new List<OrderItem>());
            o14.ThemSanPham(p1, 1); o14.ThemSanPham(p8, 2);
            Order o15 = new Order("1015", new DateTime(2026, 5, 28), OrderStatus.Pending, c4, e0, s1, new List<OrderItem>());
            o15.ThemSanPham(p12, 2); o15.ThemSanPham(p11, 1);
            foreach (Order dh in new List<Order> { o1, o2, o3, o4, o5, o6, o7, o8, o9, o10, o11, o12, o13, o14, o15 })
            {
                service.AddOrder(dh);
            }

            
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Chốt đơn hàng:");
            foreach (Order dh in new List<Order> { o1, o2, o3, o4, o5, o6, o8, o10, o11, o13 })
            {
                service.ChotDonHang(dh);
            }
            service.GiaoHang(o9); service.GiaoHang(o14);  
            service.HuyDon(o7); service.HuyDon(o15);       
            

            
            List<Product> listProduct = productDao.GetAll();
            List<Customer> listCustomer = customerDao.GetAll();
            List<Employee> listEmployee = employeeDao.GetAll();
            List<Order> listOrder = orderDao.GetAll();
            Console.WriteLine("Dữ liệu: " + listProduct.Count + " sản phẩm, " + listCustomer.Count + " khách hàng, "
                              + listEmployee.Count + " nhân viên, " + listOrder.Count + " đơn hàng, "
                              + listOrder.Sum(dh => dh.Items.Count) + " chi tiết đơn hàng");

            
            service.RefreshData();

            
            string[] danhSachCau =
            {
                "Liệt kê sản phẩm",
                "Lọc laptop theo khoảng giá, sắp xếp giảm dần",
                "Tìm sản phẩm tồn kho dưới 10",
                "Tìm khách hàng ở TP.HCM",
                "Lấy danh mục không trùng lặp",
                "Lọc đơn hoàn thành trong tháng 02/2026",
                "Nối đơn hàng với khách hàng và nhân viên",
                "Xem chi tiết và thành tiền đơn 1001",
                "Tính tổng tiền từng đơn",
                "Tính tổng doanh thu đơn hoàn thành",
                "Thống kê doanh thu theo tháng",
                "Tìm 3 sản phẩm bán nhiều nhất",
                "Tính doanh thu từng khách, gồm khách doanh thu bằng 0",
                "Tìm khách chưa từng đặt hàng",
                "Tìm sản phẩm chưa bán thành công",
                "Thống kê số đơn và doanh thu từng nhân viên",
                "Tìm khách có ít nhất 2 đơn hoàn thành",
                "LEFT JOIN khách hàng với đơn hàng",
                "Phân trang danh sách sản phẩm",
                "Tìm đơn có giá trị trên trung bình"
            };

            while (true)
            {
                Console.Write("\nNhập lựa chọn (M: menu, 1-20: chạy câu, A: chạy tất cả, 0: thoát): ");
                string dong = Console.ReadLine();
                if (dong == null) break;                
                string chon = dong.Trim();
                if (chon == "0") break;

                if (chon.Equals("M", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("================ MENU 20 CÂU TRUY VẤN ================");
                    for (int i = 0; i < danhSachCau.Length; i++)
                    {
                        Console.WriteLine("{0,2}. {1}", i + 1, danhSachCau[i]);   
                    }
                    Console.WriteLine(" A. Chạy tất cả 20 câu");
                    continue;
                }

           
                List<int> cacCau = new List<int>();
                if (chon.Equals("A", StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = 1; i <= 20; i++) cacCau.Add(i);
                }
                else
                {
           
                    if (int.TryParse(chon, out int so))
                    {
                        cacCau.Add(so);
                    }
                    else
                    {
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        continue;
                    }
                }

                foreach (int cau in cacCau)
                {
                    if (cau < 1 || cau > 20)
                    {
                        Console.WriteLine("Chỉ có câu 1 - 20!");
                        continue;
                    }
                    try
                    {
                        Console.WriteLine("--------------------------------");
                        switch (cau)
                        {
                            case 1:
                                Console.WriteLine("\n[Yêu cầu 1] Danh sách sản phẩm, sắp theo mã:");
                                PrintAll(service.req01_getProductsSortedById());
                                break;
                            case 2:
                                Console.WriteLine("Câu 2: Lọc laptop theo khoảng giá, sắp xếp giảm dần");
                                service.Req02_PrintLaptopsByPriceRange(1000, 2000);
                                break;
                            case 3:
                                Console.WriteLine(
                                    "\n[Yêu cầu 3] Sản phẩm cần bổ sung (Tồn kho dưới 10):");
                                PrintAll(service.req03_getProductsToRestock());
                                break;
                            case 4:
                                Console.WriteLine("Câu 4: Danh sách khách hàng ở Tp Hồ Chí Minh");
                                service.Req04_PrintCustomersInHCM();
                                break;
                            case 5:
                                Console.WriteLine("\n[Yêu cầu 5] Các danh mục sản phẩm không trùng lặp:");
                                PrintAll(service.req05_getUniqueCategories(), "- ");
                                break;
                            case 6:
                                Console.WriteLine("Câu 6: Lọc đơn hoàn thành trong tháng 02/2026");
                                service.Req06_PrintCompletedOrdersInFeb2026();
                                break;
                            case 7:
                                Console.WriteLine("\n[Yêu cầu 7] Đơn hàng kèm tên khách hàng và nhân viên tạo đơn:");
                                service.req07_printOrdersWithNames();
                                break;
                            case 8:
                                Console.WriteLine("Câu 8: Xem chi tiết và thành tiền đơn 1001");
                                service.Req08_PrintOrderDetail("1001");
                                break;
                            case 9:
                                Console.WriteLine(
                                    "\n[Yêu cầu 9] Tổng tiền của từng đơn hàng (Khách VIP C01 tự động giảm 10%):");
                                service.req09_printTotalPerOrder();
                                break;
                            case 10:
                                Console.WriteLine("Câu 10: Tổng doanh thu đơn hàng đã hoàn thành");
                                service.Req10_PrintTotalRevenue();
                                break;
                            case 11:
                                Console.WriteLine("\n[Yêu cầu 11] Doanh thu theo tháng trong năm:");
                                foreach (var item in service.req11_getRevenueByMonth())
                                {
                                    Console.WriteLine($"  - Tháng {item.Key}: ${item.Value:F2}");
                                }

                                break;
                            case 12:
                                Console.WriteLine("Câu 12: 3 sản phẩm đã bán nhiều nhất");
                                service.Req12_PrintTop3BestSellers();
                                break;
                            case 13:
                                Console.WriteLine("\n[Yêu cầu 13] Doanh thu theo khách hàng (Bao gồm khách doanh thu bằng 0):");
                                foreach (var item in service.req13_getRevenueByCustomer())
                                {
                                    Console.WriteLine($"  - Khách hàng {item.Key}: ${item.Value:F2}");
                                }

                                break;
                            case 14:
                                Console.WriteLine("Câu 14: Tìm khách hàng chưa đặt hàng");
                                service.Req14_PrintCustomersWithoutOrders();
                                break;
                            case 15:
                                Console.WriteLine("\n[Yêu cầu 15] Sản phẩm chưa bán trong bất kỳ đơn hoàn thành nào:");
                                PrintAll(service.req15_getUnsoldProducts());
                                break;
                            case 16:
                                Console.WriteLine("Câu 16: Thống kê số đơn hàng và doanh thu từng nhân viên");
                                service.Req16_PrintEmployeeStatistics();
                                break;
                            case 17:
                                Console.WriteLine("\n[Yêu cầu 17] Khách có ít nhất 2 đơn hoàn thành:");
                                foreach (Customer customer in service.req17_getLoyalCustomers())
                                    Console.WriteLine($"- {customer.Name}");
                                break;
                            case 18:
                                Console.WriteLine("Câu 18: Left join khách hàng với đơn hàng");
                                service.Req18_PrintCustomerOrderLeftJoin();
                                break;
                            case 19:
                                Console.WriteLine("\n[Yêu cầu 19] Phân trang danh mục sản phẩm: lấy dữ liệu ở trang tùy ý với kích thước 5 sản phẩm mỗi trang:");
                                Console.Write(">> Nhập số của trang bạn muốn xem: ");
                                string input = Console.ReadLine();
                                if (input != null) input = input.Trim();

                                if (!int.TryParse(input, out int page))
                                {
                                    Console.WriteLine("Lỗi: Số trang không hợp lệ!");
                                    break;
                                }

                                try
                                {
                                    List<Product> pagedProducts = service.req19_getProductsByPage(page);
                                    if (pagedProducts.Count == 0)
                                        Console.WriteLine("Thông báo: Trang trống!");
                                    else
                                        PrintAll(pagedProducts);
                                }
                                catch (ArgumentOutOfRangeException)
                                {
                                    Console.WriteLine("Lỗi: Số trang không hợp lệ!");
                                }

                                break;
                            case 20:
                                Console.WriteLine("Câu 20: Tìm đơn có giá trị trên trung bình");
                                service.Req20_PrintOrdersAboveAverage();
                                break;
                            default:
                                Console.WriteLine("Câu " + cau + ": " + danhSachCau[cau - 1]);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Lỗi: " + ex.Message);
                    }
                }
            }
            Console.WriteLine("Kết thúc chương trình.");
        }

       
        private static void PrintAll<T>(IEnumerable<T> items, string prefix = "")
        {
            foreach (T item in items)
                Console.WriteLine($"{prefix}{item}");
        }
    }
}
