using System;
using System.Collections.Generic;
using System.Linq;
using TechStore.DAOs;
using TechStore.Events;
using TechStore.Models.Customers;
using TechStore.Models.Employees;
using TechStore.Models.Orders;
using TechStore.Models.Products;
using TechStore.Models.Stores;

namespace TechStore.Services
{

    public class StoreService
    {
       
        private readonly IStoreDao _storeDao;
        private readonly IProductDao _productDao;
        private readonly ICustomerDao _customerDao;
        private readonly IEmployeeDao _employeeDao;
        private readonly IOrderDao _orderDao;

        
        private const int LowStockThreshold = 10;
        private volatile IReadOnlyList<Product> _products = Array.Empty<Product>();
        private volatile IReadOnlyList<Order> _orders = Array.Empty<Order>();
        private volatile IReadOnlyList<Customer> _customers = Array.Empty<Customer>();
        private volatile IReadOnlyList<Employee> _employees = Array.Empty<Employee>();

      
        public StoreService(IStoreDao storeDao, IProductDao productDao, ICustomerDao customerDao,
                            IEmployeeDao employeeDao, IOrderDao orderDao)
        {
            _storeDao = storeDao;
            _productDao = productDao;
            _customerDao = customerDao;
            _employeeDao = employeeDao;
            _orderDao = orderDao;
        }


        public event OrderCompletedHandler OrderCompleted;

        protected virtual void OnOrderCompleted(OrderEventArgs e)
        {
            OrderCompleted?.Invoke(this, e);
        }

        public void RefreshData()
        {
            _products = _productDao.GetAll();
            _orders = _orderDao.GetAll();
            _customers = _customerDao.GetAll();
            _employees = _employeeDao.GetAll();
        }
        
        public void AddStore(Store ch) => _storeDao.Add(ch);
        public void AddProduct(Product sp) => _productDao.Add(sp);


        public void AddCustomer(Customer kh)
        {
            kh.ChuaHoaNgaySinh();
            kh.ChuanHoaTen();
            _customerDao.Add(kh);
        }

     
        public void AddEmployee(Employee nv)
        {
            nv.ChuanHoaTen();
            _employeeDao.Add(nv);
        }

        public void AddOrder(Order dh) => _orderDao.Add(dh);

        public void ChotDonHang(Order x)
        {
            x.Status = OrderStatus.Completed;
            OnOrderCompleted(new OrderEventArgs(x));
        }


        public void GiaoHang(Order x) => x.Status = OrderStatus.Shipping;


        public void HuyDon(Order x) => x.Status = OrderStatus.Cancelled;



        /*  Câu 1: Danh sách sản phẩm, sắp xếp theo mã
         *  Lời giải:
         *    B1. OrderBy(p => p.Id, StringComparer.Ordinal): Sắp xếp danh sách sản phẩm theo mã Id tăng dần (theo thứ tự bảng mã Ordinal)
         *    B2. ToList(): Chuyển kết quả truy vấn thành danh sách List<Product>
         *  SQL tương đương:
         *    SELECT * FROM Product
         *    ORDER BY productId ASC;
         */    
        public List<Product> req01_getProductsSortedById() =>
            _products.OrderBy(p => p.Id, StringComparer.Ordinal).ToList();

        /*  Câu 2: Lọc laptop theo khoảng giá, sắp xếp giảm dần
         *  Lời giải:
         *    B1. where sp is Laptop: chỉ giữ sản phẩm là Laptop
         *    B2. where giá trong [res1, res2]
         *    B3. orderby giá descending: sắp xếp giá giảm dần
         *  SQL tương đương:
         *    SELECT * FROM Product
         *    WHERE category = 'LAPTOP' AND price BETWEEN 1000 AND 2000
         *    ORDER BY price DESC;
         */
        
        public void Req02_PrintLaptopsByPriceRange(decimal res1, decimal res2)
        {
            List<Product> listProduct = _productDao.GetAll();
            Console.WriteLine("Khoảng giá: " + res1 + " - " + res2);
            var ketQua = from sp in listProduct
                         where sp is Laptop
                         where sp.Price >= res1 && sp.Price <= res2
                         orderby sp.Price descending
                         select sp;
            foreach (Product sp in ketQua)
            {
                Console.WriteLine(sp);
            }
        }

        /*  Câu 3: Sản phẩm cần bổ sung (Tồn kho dưới ngưỡng LowStockThreshold)
         *  Lời giải:
         *    B1. Where(p => p.Stock < LowStockThreshold): Lọc các sản phẩm có số lượng tồn kho nhỏ hơn ngưỡng quy định
         *    B2. ToList(): Chuyển kết quả lọc thành danh sách List<Product>
         *  SQL tương đương:
         *    SELECT * FROM Product
         *    WHERE stock < 10;
         */
        public List<Product> req03_getProductsToRestock() =>
            _products.Where(p => p.Stock < LowStockThreshold).ToList();

        /*  Câu 4: Danh sách khách hàng ở Tp Hồ Chí Minh
         *  Lời giải:
         *    B1. let dc: đưa địa chỉ về chữ thường để so sánh không phân biệt hoa/thường
         *    B2. where: địa chỉ chứa "hồ chí minh" hoặc "hcm"
         *    B3. foreach: viết hoa chữ cái đầu mỗi từ của địa chỉ rồi in ra
         *  SQL tương đương:
         *    SELECT customerId, name, address FROM Customer
         *    WHERE LOWER(address) LIKE '%hồ chí minh%' OR LOWER(address) LIKE '%hcm%';
         */
  public void Req04_PrintCustomersInHCM()
        {
            List<Customer> listCustomer = _customerDao.GetAll();
            var ketQua = from kh in listCustomer
                         let dc = kh.Address.ToLower()
                         where dc.Contains("hồ chí minh") || dc.Contains("hcm")
                         select kh;
            foreach (Customer kh in ketQua)
            {
                string[] a = kh.Address.ToLower().Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string res = "";
                foreach (string x in a)
                {
                    res += char.ToUpper(x[0]);
                    for (int i = 1; i < x.Length; i++)
                    {
                        res += x[i];
                    }
                    res += " ";
                }
                res = res.Trim();
                Console.WriteLine("Mã KH: " + kh.Id + " Tên: " + kh.Name + " Địa chỉ: " + res);
            }
        }

        /*  Câu 5: Các danh mục sản phẩm không trùng lặp
         *  Lời giải:
         *    B1. Select(p => p.Category): Trích xuất tên danh mục của từng sản phẩm
         *    B2. Distinct(): Loại bỏ các tên danh mục bị trùng lặp
         *    B3. ToList(): Chuyển danh sách danh mục duy nhất thành List<string>
         *  SQL tương đương:
         *    SELECT DISTINCT categoryName FROM Product;
         */
        public List<string> req05_getUniqueCategories() =>
            _products.Select(p => p.Category).Distinct().ToList();

        /*  Câu 6: Lọc đơn hoàn thành trong tháng 02/2026
         *  Lời giải:
         *    B1. where Status == Completed: bỏ đơn đang giao, chờ xử lý, đã hủy
         *    B2. where tháng == 2 và năm == 2026 dựa trên DateTime
         *  SQL tương đương:
         *    SELECT * FROM [Order]
         *    WHERE status = 'COMPLETED' AND MONTH(orderDate) = 2 AND YEAR(orderDate) = 2026;
         */
        public void Req06_PrintCompletedOrdersInFeb2026()
        {
            List<Order> listOrder = _orderDao.GetAll();
            var ketQua = from dh in listOrder
                         where dh.Status == OrderStatus.Completed
                         where dh.Date.Month == 2 && dh.Date.Year == 2026
                         select dh;
            foreach (Order dh in ketQua)
            {
                Console.WriteLine(dh);
            }
        }

        /*  Câu 7: Đơn hàng kèm tên khách hàng và nhân viên tạo đơn
         *  Lời giải:
         *    B1. foreach (Order order in _orders): Duyệt qua danh sách các đơn hàng
         *    B2. Console.WriteLine(order): In ra thông tin chi tiết của từng đơn hàng (bao gồm Tên khách hàng và Tên nhân viên đã được định nghĩa trong hàm ToString của Order)
         *  SQL tương đương:
         *    SELECT o.orderId, o.orderDate, c.name AS customerName, e.name AS employeeName, o.totalPrice
         *    FROM [Order] o
         *    JOIN Customer c ON o.customerId = c.customerId
         *    JOIN Employee e ON o.employeeId = e.employeeId;
         */
        public void req07_printOrdersWithNames()
        {
            foreach (Order order in _orders)
                Console.WriteLine(order);
        }

        /*  Câu 8: Xem chi tiết và thành tiền đơn 1001
         *  Lời giải:
         *    B1. where mã đơn == tmp rồi FirstOrDefault(): lấy đơn đầu tiên khớp, kh có thì null
         *        (Java: findFirst() trả Optional)
         *    B2. khác null thì in từng chi tiết + tổng tiền, null thì in "Lỗi -1"
         *        (Java: ifPresentOrElse)
         *    Thành tiền mỗi dòng = Price * Quantity (SubTotal),
         *    tổng tiền đã trừ chiết khấu nếu là khách VIP (TongTien)
         *  SQL tương đương:
         *    SELECT p.name, oi.quantity, p.price * oi.quantity AS subTotal
         *    FROM OrderItem oi JOIN Product p ON oi.productId = p.productId
         *    WHERE oi.orderId = '1001';
         */
        public void Req08_PrintOrderDetail(string tmp)
        {
            List<Order> listOrder = _orderDao.GetAll();
            Order dh = (from d in listOrder
                        where d.OrderId.Equals(tmp, StringComparison.OrdinalIgnoreCase)
                        select d).FirstOrDefault();
            if (dh != null)
            {
                Console.WriteLine("Mã đơn: " + dh.OrderId + " Khách hàng: " + dh.Customer.Name);
                foreach (OrderItem item in dh.Items)
                {
                    Console.WriteLine("- " + item);
                }
                Console.WriteLine("Tổng tiền: " + dh.TotalPrice);
            }
            else
            {
                Console.WriteLine("Lỗi -1");
            }
        }

        /*  Câu 9: Tổng tiền của từng đơn hàng
         *  Lời giải:
         *    B1. Select(o => ...): Biến đổi từng đơn hàng thành chuỗi định dạng bao gồm Mã đơn và Tổng tiền (định dạng 2 chữ số thập phân, tự động tính chiết khấu nếu là khách VIP)
         *    B2. ToList(): Tạo danh sách các chuỗi kết quả
         *    B3. ForEach(Console.WriteLine): Duyệt qua và in từng chuỗi ra màn hình console
         *  SQL tương đương:
         *    SELECT orderId, totalPrice FROM [Order];
         */
        public void req09_printTotalPerOrder() =>
            _orders.Select(o => $"Đơn {o.OrderId}: ${o.TotalPrice:F2}")
                .ToList()
                .ForEach(Console.WriteLine);
        
        /*  Câu 10: Tổng doanh thu đơn hàng đã hoàn thành
         *  Lời giải:
         *    B1. where Status == Completed
         *    B2. select TongTien: đổi mỗi đơn thành số tiền (Java: mapToDouble)
         *    B3. Sum(): cộng tất cả lại
         *  SQL tương đương:
         *    SELECT SUM(totalPrice) FROM [Order] WHERE status = 'COMPLETED';
         */
        public void Req10_PrintTotalRevenue()
        {
            List<Order> listOrder = _orderDao.GetAll();
            decimal res = (from dh in listOrder
                          where dh.Status == OrderStatus.Completed
                          select dh.TotalPrice).Sum();
            Console.WriteLine("Tổng doanh thu: " + res);
        }

        /*  Câu 11: Doanh thu theo tháng trong năm
         *  Lời giải:
         *    B1. Where(o => o.IsCompleted): Lọc các đơn hàng đã hoàn thành
         *    B2. GroupBy(o => o.Date.Month): Gom nhóm các đơn hàng theo tháng tạo đơn
         *    B3. OrderBy(g => g.Key): Sắp xếp các nhóm theo thứ tự tháng tăng dần
         *    B4. ToDictionary(...): Chuyển thành Dictionary với Key là Tháng và Value là Tổng doanh thu (g.Sum(o => o.TotalPrice)) của tháng đó
         *  SQL tương đương:
         *    SELECT MONTH(orderDate) AS month, SUM(totalPrice) AS revenue
         *    FROM [Order]
         *    WHERE status = 'COMPLETED'
         *    GROUP BY MONTH(orderDate)
         *    ORDER BY month ASC;
         */
        public Dictionary<int, decimal> req11_getRevenueByMonth() =>
            _orders
                .Where(o => o.IsCompleted)
                .GroupBy(o => o.Date.Month)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Sum(o => o.TotalPrice));

        /*  Câu 12: 3 sản phẩm đã bán nhiều nhất
         *  Lời giải:
         *    B1. where Status == Completed: chỉ tính đơn đã bán thành công
         *    B2. from item in dh.Items: "trải phẳng" chi tiết của tất cả đơn (Java: flatMap)
         *    B3. group item.Quantity by item.Product: gom số lượng theo từng sản phẩm
         *        rồi g.Sum() cộng lại (Java: groupingBy + summingInt)
         *    B4. orderby tổng giảm dần, Take(3) lấy 3 sản phẩm đầu (Java: limit(3))
         *  SQL tương đương:
         *    SELECT TOP 3 p.name, SUM(oi.quantity) AS daBan
         *    FROM OrderItem oi
         *    JOIN [Order] o ON oi.orderId = o.orderId
         *    JOIN Product p ON oi.productId = p.productId
         *    WHERE o.status = 'COMPLETED'
         *    GROUP BY p.name
         *    ORDER BY daBan DESC;
         */
        public void Req12_PrintTop3BestSellers()
        {
            List<Order> listOrder = _orderDao.GetAll();
            var thongKe = from dh in listOrder
                          where dh.Status == OrderStatus.Completed
                          from item in dh.Items
                          group item.Quantity by item.Product into g
                          let daBan = g.Sum()
                          orderby daBan descending
                          select new { SanPham = g.Key, DaBan = daBan };
            foreach (var x in thongKe.Take(3))
            {
                Console.WriteLine(x.SanPham.Name + " đã bán: " + x.DaBan);
            }
        }

        /*  Câu 13: Doanh thu theo khách hàng (Bao gồm khách doanh thu bằng 0)
         *  Lời giải:
         *    B1. GroupBy(o => o.Customer.Id) & ToDictionary(...): Lọc đơn Completed, gom nhóm theo mã khách hàng và tính tổng chi tiêu của từng khách có đơn
         *    B2. foreach (Customer customer in _customers): Duyệt qua tất cả khách hàng trong hệ thống
         *    B3. if (!revenue.ContainsKey(...)): Nếu khách hàng chưa có trong Dictionary (chưa mua đơn nào), gán doanh thu bằng 0m
         *  SQL tương đương:
         *    SELECT c.customerId, ISNULL(SUM(o.totalPrice), 0) AS revenue
         *    FROM Customer c
         *    LEFT JOIN [Order] o ON c.customerId = o.customerId AND o.status = 'COMPLETED'
         *    GROUP BY c.customerId;
         */
        public Dictionary<string, decimal> req13_getRevenueByCustomer()
        {
            Dictionary<string, decimal> revenue = _orders
                .Where(o => o.IsCompleted)
                .GroupBy(o => o.Customer.Id)
                .ToDictionary(g => g.Key, g => g.Sum(o => o.TotalPrice));

            foreach (Customer customer in _customers)
            {
                if (!revenue.ContainsKey(customer.Id))
                {
                    revenue.Add(customer.Id, 0m);
                }
            }

            return revenue;
        }

        /*  Câu 14: Tìm khách hàng chưa đặt hàng
         *  Lời giải:
         *    Với mỗi khách hàng, dùng !Any(...) kiểm tra trong listOrder
         *    kh có đơn nào mang mã khách đó -> khách chưa từng đặt hàng (Java: noneMatch)
         *  SQL tương đương (NOT EXISTS):
         *    SELECT * FROM Customer c
         *    WHERE NOT EXISTS (SELECT 1 FROM [Order] o WHERE o.customerId = c.customerId);
         */
        public void Req14_PrintCustomersWithoutOrders()
        {
            List<Customer> listCustomer = _customerDao.GetAll();
            List<Order> listOrder = _orderDao.GetAll();
            var ketQua = from kh in listCustomer
                         where !listOrder.Any(dh => dh.Customer.Id.Equals(kh.Id, StringComparison.OrdinalIgnoreCase))
                         select kh;
            foreach (Customer kh in ketQua)
            {
                Console.WriteLine(kh);
            }
        }

        /*  Câu 15: Sản phẩm chưa bán trong bất kỳ đơn hoàn thành nào
         *  Lời giải:
         *    B1. SelectMany(o => o._items): Trải phẳng danh sách chi tiết sản phẩm của các đơn hàng Completed
         *    B2. HashSet<string>(...): Lưu danh sách mã sản phẩm đã bán vào HashSet để tra cứu nhanh với độ phức tạp O(1)
         *    B3. Where(p => !soldProductIds.Contains(p.Id)): Lọc các sản phẩm có mã không nằm trong HashSet sản phẩm đã bán
         *  SQL tương đương:
         *    SELECT * FROM Product p
         *    WHERE p.productId NOT IN (
         *        SELECT DISTINCT oi.productId
         *        FROM OrderItem oi
         *        JOIN [Order] o ON oi.orderId = o.orderId
         *        WHERE o.status = 'COMPLETED'
         *    );
         */    
        public List<Product> req15_getUnsoldProducts()
        {

            HashSet<string> soldProductIds = new HashSet<string>(
                _orders.Where(o => o.IsCompleted)
                    .SelectMany(o => o.Items)
                    .Select(i => i.Product.Id)
            );
            return _products.Where(p => !soldProductIds.Contains(p.Id)).ToList();
        }

        /*  Câu 16: Thống kê số đơn hàng và doanh thu từng nhân viên
         *  Lời giải:
         *    B1. group nv by mã nv, lấy g.First(): loại nhân viên trùng mã (giữ người cũ)
         *        (Java: toMap(mã nv, nv, (nvCu, nvMoi) -> nvCu))
         *    B2. Với mỗi nhân viên: lọc đơn Completed do nhân viên đó lập
         *        -> Count() ra số đơn, Sum() ra doanh thu
         *    Nhân viên kh có đơn vẫn được in với 0 đơn, 0 tiền
         *  SQL tương đương:
         *    SELECT e.employeeId, e.name, COUNT(o.orderId) AS soDon, ISNULL(SUM(o.totalPrice), 0) AS doanhThu
         *    FROM Employee e
         *    LEFT JOIN [Order] o ON o.employeeId = e.employeeId AND o.status = 'COMPLETED'
         *    GROUP BY e.employeeId, e.name;
         */
        public void Req16_PrintEmployeeStatistics()
        {
            List<Employee> listEmployee = _employeeDao.GetAll();
            List<Order> listOrder = _orderDao.GetAll();
            var dsNhanVien = from nv in listEmployee
                             group nv by nv.EmployeeId into g
                             select g.First();
            foreach (Employee nv in dsNhanVien)
            {
                string vaiTro = (nv is Manager) ? "Manager" : "Sales";
                var donCuaNv = from dh in listOrder
                               where dh.Status == OrderStatus.Completed
                               where dh.Employee.EmployeeId.Equals(nv.EmployeeId, StringComparison.OrdinalIgnoreCase)
                               select dh;
                int countDh = donCuaNv.Count();
                decimal tongTien = donCuaNv.Sum(dh => dh.TotalPrice);
                Console.WriteLine("Mã nv: " + nv.EmployeeId + " tên: " + nv.Name + " Chức vụ: " + vaiTro +
                                  " số đơn: " + countDh + " tổng tiền: " + tongTien);
            }
        }

        /*  Câu 17: Khách hàng có ít nhất 2 đơn hoàn thành
         *  Lời giải:
         *    B1. Where(o => o.IsCompleted): Lọc các đơn hàng đã chốt/hoàn thành
         *    B2. GroupBy(o => o.Customer): Gom nhóm đơn hàng theo đối tượng khách hàng
         *    B3. Where(g => g.Count() >= 2): Lọc giữ lại các nhóm khách hàng có từ 2 đơn hoàn thành trở lên
         *    B4. Select(g => g.Key): Lấy đối tượng Customer đại diện cho mỗi nhóm
         *  SQL tương đương:
         *    SELECT c.customerId, c.name
         *    FROM Customer c
         *    JOIN [Order] o ON c.customerId = o.customerId
         *    WHERE o.status = 'COMPLETED'
         *    GROUP BY c.customerId, c.name
         *    HAVING COUNT(o.orderId) >= 2;
         */
        public List<Customer> req17_getLoyalCustomers() =>
            _orders
                .Where(o => o.IsCompleted)
                .GroupBy(o => o.Customer)          
                .Where(g => g.Count() >= 2) 
                .Select(g => g.Key)
                .ToList();

        /*  Câu 18: Left join khách hàng với đơn hàng
         *  Lời giải:
         *    Dùng "join ... into" (group join): mỗi khách hàng (bảng bên TRÁI) đi kèm
         *    danh sách đơn của khách đó:
         *    - có đơn: in từng đơn kèm sản phẩm
         *    - kh có đơn (danh sách rỗng): vẫn in khách hàng với "Đơn mua: NULL" -> đúng bản chất LEFT JOIN
         *    So khớp mã bằng ToUpper() hai bên để kh phân biệt hoa/thường (giống equalsIgnoreCase bên Java)
         *  SQL tương đương:
         *    SELECT c.customerId, c.name, o.orderId
         *    FROM Customer c LEFT JOIN [Order] o ON c.customerId = o.customerId;
         */
  public void Req18_PrintCustomerOrderLeftJoin()
        {
            List<Customer> listCustomer = _customerDao.GetAll();
            List<Order> listOrder = _orderDao.GetAll();
            var leftJoin = from kh in listCustomer
                           join dh in listOrder
                                on kh.Id.ToUpper() equals dh.Customer.Id.ToUpper()
                                into dhOfKh
                           select new { KhachHang = kh, DhOfKh = dhOfKh.ToList() };
            foreach (var x in leftJoin)
            {
                Customer kh = x.KhachHang;
                if (x.DhOfKh.Count > 0)
                {
                    foreach (Order dh in x.DhOfKh)
                    {
                        Console.WriteLine("Khách hàng: " + kh.Name + " Mã khách hàng: " + kh.Id + " Mã đơn hàng: " + dh.OrderId);
                        foreach (OrderItem sp in dh.Items)
                        {
                            Console.WriteLine(" tên sản phẩm: " + sp.Product.Name + " số lượng: " + sp.Quantity);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Khách hàng: " + kh.Name + " Mã khách hàng: " + kh.Id + " Đơn mua: " + "NULL");
                }
            }
        }

        /*  Câu 19: Phân trang danh sách sản phẩm (Trang n, mỗi trang 5 sản phẩm)
         *  Lời giải:
         *    B1. if (page <= 0): Kiểm tra số trang nhập vào hợp lệ (> 0)
         *    B2. Skip((page - 1) * pageSize): Bỏ qua các sản phẩm thuộc các trang trước đó
         *    B3. Take(pageSize): Lấy tối đa 5 sản phẩm thuộc trang hiện tại
         *  SQL tương đương (SQL Server OFFSET-FETCH):
         *    SELECT * FROM Product
         *    ORDER BY productId
         *    OFFSET (page - 1) * 5 ROWS
         *    FETCH NEXT 5 ROWS ONLY;
         */    
        public List<Product> req19_getProductsByPage(int page)
        {
            if (page <= 0)
                throw new ArgumentOutOfRangeException(nameof(page), "Số trang phải lớn hơn 0.");

            int pageSize = 5; 

            return _products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        /*  Câu 20: Tìm đơn có giá trị trên trung bình
         *  Lời giải:
         *    B1. Average(TongTien): tính giá trị trung bình của tất cả đơn
         *        danh sách rỗng thì lấy 0.0 để tránh lỗi (Java: average().orElse(0.0))
         *    B2. where tổng tiền > trung bình rồi in ra
         *  SQL tương đương (truy vấn con):
         *    SELECT orderId, customerId, totalPrice FROM [Order]
         *    WHERE totalPrice > (SELECT AVG(totalPrice) FROM [Order]);
         */
 public void Req20_PrintOrdersAboveAverage()
        {
            List<Order> listOrder = _orderDao.GetAll();
            decimal tmp1 = listOrder.Count > 0
                ? (from dh in listOrder select dh.TotalPrice).Average()
                : 0.0m;
            Console.WriteLine("Giá trị trung bình hiện tại: " + tmp1);
            var ketQua = from dh in listOrder
                         where dh.TotalPrice > tmp1
                         select dh;
            foreach (Order dh in ketQua)
            {
                Console.WriteLine("Đơn hàng: " + dh.OrderId + " Khách hàng: " + dh.Customer.Name + " tổng tiền: " + dh.TotalPrice);
            }
        }
    }
}
