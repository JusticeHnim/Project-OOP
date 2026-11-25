namespace TechStore.Models.Employees
{

    public abstract class Employee
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string StoreId { get; set; }
        public string ManagerId { get; set; }
        public string Role { get; set; }
        public double CommissionRate { get; set; }

        protected Employee(string employeeId, string name, string storeId, string managerId,
                           string role, double commissionRate)
        {
            EmployeeId = employeeId;
            Name = name;
            StoreId = storeId;
            ManagerId = managerId;
            Role = role;
            CommissionRate = commissionRate;
        }

        public void ChuanHoaTen()
        {
            string[] a = Name.ToLower().Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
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
            Name = res.Trim();
        }

        public override string ToString() =>
            "Mã nv: " + EmployeeId + " Tên nv: " + Name + " Chức vụ: " + Role +
            " Chi nhánh: " + StoreId +
            " Quản lý bởi: " + (ManagerId ?? "Không có");   
    }
}
