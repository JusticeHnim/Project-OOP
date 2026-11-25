using TechStore.Interfaces;

namespace TechStore.Models.Customers
{
    public class VipCustomer : Customer, IDiscountable
    {
        public VipCustomer(string customerId, string name, string birthDate, string address, string phone, string email)
            : base(customerId, name, birthDate, address, phone, email, "Vip") { }

        public decimal DiscountRate => 0.1m;

        public override string ToString() => base.ToString() + "\nĐược giảm giá: " + (DiscountRate * 100) + "%";
    }
}
