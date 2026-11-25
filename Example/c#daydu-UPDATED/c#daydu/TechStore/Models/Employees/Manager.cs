namespace TechStore.Models.Employees
{

    public class Manager : Employee
    {
        public Manager(string employeeId, string name, string storeId)
            : base(employeeId, name, storeId, null, "Manager", 0.05) { }

        public override string ToString() => base.ToString() + " Hoa hồng: " + (CommissionRate * 100) + "%";
    }
}
