namespace TechStore.Models.Customers
{
    public class RegularCustomer : Customer
    {
        public RegularCustomer(string customerId, string name, string birthDate, string address, string phone, string email)
            : base(customerId, name, birthDate, address, phone, email, "Regular") { }

        public override string ToString() => base.ToString() + " ";
    }
}
