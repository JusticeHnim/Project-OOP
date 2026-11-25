using System.Collections.Generic;
using TechStore.Models.Employees;

namespace TechStore.DAOs
{

    public interface IEmployeeDao
    {
        void Add(Employee employee);
        Employee GetById(string id);
        List<Employee> GetAll();
    }
}
