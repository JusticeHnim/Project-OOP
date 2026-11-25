namespace TechStore.Models.Employees
{

    public class Salesman : Employee
    {
        public Salesman(string employeeId, string name, string storeId)
            : base(employeeId, name, storeId, null, "Salesman", 0.02) { }

        public Salesman(string employeeId, string name, string storeId, string managerId)
            : base(employeeId, name, storeId, managerId, "Salesman", 0.02) { }

        public override string ToString() => base.ToString() + " Hoa hồng: " + (CommissionRate * 100) + "%";
    }
}
