package TechStore.DAOs.Impl;

import TechStore.DAOs.EmployeeDao;
import TechStore.Models.Employees.Employee;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

public class EmployeeDaoInMemoryImpl implements EmployeeDao {
    private final Map<String, Employee> employeeDb = new LinkedHashMap<>();

    @Override
    public void add(Employee employee) {
        employeeDb.put(employee.getEmployeeId(), employee);
    }

    @Override
    public Employee getById(String id) {
        return employeeDb.get(id);
    }

    @Override
    public List<Employee> getAll() {
        return new ArrayList<>(employeeDb.values());
    }
}
