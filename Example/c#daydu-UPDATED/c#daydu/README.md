# TechStore – bản C# (.NET Framework 4.7)

Chuyển từ bản Java (`ht_java\TechStore`, kiến trúc Model – DAO – Service – Main) sang C#.
Giữ nguyên dữ liệu (12 SP, 8 KH, 4 NV, 15 đơn, 31 chi tiết), menu M / 1–20 / A / 0. Bản ĐẦY ĐỦ 20 câu: câu chẵn (Hoàng Trọng) + câu lẻ (thành viên cùng nhóm, đã chỉnh cho đúng LINQ query syntax theo yêu cầu thầy).
Phần thân (Model, DAO, sự kiện, Service) dùng chung tên thuộc tính với bản C# gộp của nhóm (`Chuan_C#`).

## Cách chạy
1. Mở `TechStore.sln` bằng Visual Studio (2019 / 2022, cài workload **.NET desktop development**).
2. Nếu VS báo thiếu ".NET Framework 4.7 targeting pack": chọn tải về, hoặc chuột phải project → Properties → Target framework → chọn 4.7.x / 4.8 có sẵn.
3. Bấm **Ctrl + F5** (chạy không debug, cửa sổ console không tự tắt).
4. Gõ `M` xem menu, `A` chạy cả 20 câu, số `1..20` chạy từng câu, `0` thoát.

## Cấu trúc thư mục
```
TechStore/
├─ Models/        Category
│  ├─ Products/   Product (abstract) → Laptop, SmartPhone, Tablet, Accessory
│  ├─ Customers/  Customer (abstract) → RegularCustomer, VipCustomer
│  ├─ Employees/  Employee (abstract) → Manager, Salesman
│  ├─ Orders/     Order, OrderItem, OrderStatus (enum)
│  └─ Stores/     Store
├─ Interfaces/    IDiscountable, IReturnable
├─ Events/        OrderCompletedHandler (delegate), OrderEventArgs
├─ DAOs/          IStoreDao, IProductDao, ICustomerDao, IEmployeeDao, IOrderDao
│  └─ Impl/       ...DaoInMemoryImpl (Dictionary + List)
├─ Services/      StoreService (nghiệp vụ + sự kiện + req01..req19 câu lẻ + Req02..Req20 câu chẵn)
└─ Program.cs     tạo dữ liệu + menu
```

## Summary of Changes (Java → C#)

| Java | C# | Ghi chú |
|---|---|---|
| `private` field + `getX()/setX()` | auto-property `public string Name { get; set; }` | Ngắn gọn, vẫn đóng gói |
| `public abstract int getTgBaoHanh()` | `public abstract int TgBaoHanh { get; }` + `=> 24` | Expression-bodied |
| `extends` / `implements` / `super(...)` | `: Product, IReturnable` / `: base(...)` | Kế thừa + interface |
| `@Override` | `override` (bắt buộc, kèm `virtual`/`abstract` ở lớp cha) | Đa hình |
| Tên interface `Discountable` | `IDiscountable` | Quy ước C#: tiền tố I |
| camelCase method `chotDonHang` | PascalCase `ChotDonHang` | Quy ước C# |
| `private final StoreDao storeDao` | `private readonly IStoreDao _storeDao` | `_camelCase` cho field private |
| Package `TechStore.Models.Products`… | namespace `TechStore.Models.Products`… (thư mục con) | Giống cấu trúc package bên Java |
| `getCustomerId()`, `getProductId()` | `Id` | Tên chung với bản C# của nhóm |
| `getCategoryId()` / `getOrderDate()` | `Category` / `Date` | |
| `getTongTien()` | `TotalPrice` (+ `Subtotal`, `IsCompleted`) | |
| `double` (giá, tiền) | `decimal` | Kiểu chuẩn cho tiền trong C#, tránh sai số làm tròn |
| `LinkedHashMap` | `Dictionary<TKey,TValue>` + `List<T>` giữ thứ tự | |
| `ArrayList` / `List` | `List<T>` | |
| `LocalDate.of(2026,1,15)` | `new DateTime(2026,1,15)` | |
| `instanceof` + ép kiểu | `if (Customer is IDiscountable d)` | Pattern matching |
| `IllegalArgumentException` | `ArgumentException` | |
| `Integer.parseInt` + `catch NumberFormatException` | `int.TryParse(chon, out int so)` | Kh cần bắt ngoại lệ |
| `OrderListener` + `OrderEvent extends EventObject` + `List<listener>` + `fire...()` | `delegate OrderCompletedHandler` + `event` + `OrderEventArgs : EventArgs` + `OnOrderCompleted()` | Delegate–Event thật của C# |
| `service.addOrderListen(e -> ...)` | `service.OrderCompleted += (sender, e) => ...` | Đăng ký bằng `+=` |
| Stream `filter` | `where` | LINQ query syntax |
| `sorted(...).reversed()` | `orderby ... descending` | |
| `map` / `mapToDouble` | `select` | |
| `flatMap` | `from ... from ...` (2 mệnh đề from) | |
| `groupingBy + summingInt` | `group ... by ... into g` + `g.Sum()` | |
| `toMap(..., (cu, moi) -> cu)` | `group nv by nv.EmployeeId into g select g.First()` | Bỏ trùng mã |
| `noneMatch` | `!Any(...)` | |
| Lọc từng khách (LEFT JOIN thủ công) | `join ... into` (group join) | LEFT JOIN chuẩn LINQ |
| `findFirst()` + `Optional.ifPresentOrElse` | `FirstOrDefault()` + kiểm tra `null` | |
| `limit(3)` | `Take(3)` | |
| `average().orElse(0.0)` | `Count > 0 ? Average() : 0.0` | Tránh lỗi danh sách rỗng |
| `System.out.println` / `printf("%2d")` | `Console.WriteLine` / `"{0,2}"` | |
| `Scanner.hasNextLine()` | `Console.ReadLine() == null` | |
| Comment `//` | XML doc `/// <summary>` + comment Lời giải / SQL tương đương | |

## Khác biệt nhỏ khi so kết quả với bản Java
- Số tiền: Java in `1500.0`, C# (decimal) in `1500` hoặc `3600.0` (cùng giá trị).
- Trạng thái: Java in `COMPLETED`, C# in `Completed` (quy ước tên enum của C#).
- Câu 12 & 16: Java dùng HashMap nên thứ tự dòng ngẫu nhiên; C# giữ thứ tự thêm vào. Số liệu y hệt.

## Các chỗ đã chỉnh ở 10 câu lẻ (cho đúng yêu cầu thầy: truy vấn viết như SQL)
| Câu | Trước | Sau |
|---|---|---|
| 7 | `from o select o` rồi in cả đơn, không có join | `join` khách hàng + `join` nhân viên, `select new { ... }` đúng câu SQL |
| 13 | `group` + vòng `foreach` / `ContainsKey` để thêm khách 0đ | LEFT JOIN `join ... into g`, `g.Sum(...)` tự ra 0 cho khách chưa mua |
| 15 | `HashSet` + lọc | Truy vấn con `soldQuery` + `where !soldQuery.Contains(p.Id)` (giống NOT IN) |
| 19 | `Skip/Take` không sắp xếp | Thêm `orderby p.Id` (giống ORDER BY bắt buộc khi OFFSET) |
| 3 | Tiêu đề ghi "Đã trừ đi số lượng bán ra" (code không trừ) | Sửa tiêu đề cho đúng |
| Program | `string? input` (cú pháp C# 8) | `string input` + kiểm tra null (chạy được trên C# 7.3) |

