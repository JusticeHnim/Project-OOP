using System;
using System.Collections.Generic;
using System.Linq;
using TechStore.Interfaces;
using TechStore.Models.Customers;
using TechStore.Models.Employees;
using TechStore.Models.Products;
using TechStore.Models.Stores;

namespace TechStore.Models.Orders
{

    public class Order
    {
        public string OrderId { get; set; }
        public DateTime Date { get; set; }        
        public OrderStatus Status { get; set; }
        public Customer Customer { get; set; }
        public Employee Employee { get; set; }
        public Store Store { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order(string orderId, DateTime orderDate, OrderStatus status, Customer customer,
                     Employee employee, Store store, List<OrderItem> items)
        {
            OrderId = orderId;
            Date = orderDate;
            Status = status;
            Customer = customer;
            Employee = employee;
            Store = store;
            Items = items;
        }
        
        public bool IsCompleted => Status == OrderStatus.Completed;
        
        public void ThemSanPham(Product sanPham, int soLuong)
        {
            if (soLuong <= 0)
                throw new ArgumentException("Số lượng mua của đơn " + OrderId + " phải lớn > 0");
            Items.Add(new OrderItem(sanPham, soLuong));
        }

        public decimal TotalPrice
        {
            get
            {
                decimal discountRate = Customer is IDiscountable discountable ? discountable.DiscountRate : 0m;
                return Subtotal * (1m - discountRate);
            }
        }
        
        public decimal Subtotal => Items.Sum(item => item.SubTotal);

        public override string ToString()
        {
            string res = "Mã đơn: " + OrderId + " Ngày tạo: " + Date.ToString("yyyy-MM-dd") + " Trạng thái: " + Status +
                         "\nKhách hàng: " + Customer.Name + " Nhân viên lập đơn: " + Employee.Name +
                         "\nChi nhánh: " + Store.StoreName + " Chi tiết đơn hàng: \n";
            foreach (OrderItem item in Items)
            {
                res += "-" + item + "\n";
            }
            res += "Tổng tiền thanh toán: " + TotalPrice;
            return res;
        }
    }
}
