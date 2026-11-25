package TechStore.DAOs;

import TechStore.Models.Employees.Employee;
import java.util.List;

public interface EmployeeDao {
    void add(Employee employee);
    Employee getById(String id);
    List<Employee> getAll();
}
