using System.Collections.Generic;
using TechStore.Models.Employees;

namespace TechStore.DAOs.Impl
{

    public class EmployeeDaoInMemoryImpl : IEmployeeDao
    {
        private readonly Dictionary<string, Employee> _employeeDb = new Dictionary<string, Employee>();
        private readonly List<Employee> _thuTu = new List<Employee>();

        public void Add(Employee employee)
        {
            Employee cu;
            if (_employeeDb.TryGetValue(employee.EmployeeId, out cu))
                _thuTu[_thuTu.IndexOf(cu)] = employee;    
            else
                _thuTu.Add(employee);
            _employeeDb[employee.EmployeeId] = employee;
        }

        public Employee GetById(string id)
        {
            Employee kq;
            return _employeeDb.TryGetValue(id, out kq) ? kq : null;
        }

        public List<Employee> GetAll()
        {
            return new List<Employee>(_thuTu);   
        }
    }
}
