using JWT_API.Models;

namespace JWT_API.Services
{
    public interface IEmployeeService
    {
        Employee?GetEmployee(int id);

        IEnumerable<Employee> GetAllEmployee();

        Employee Add(Employee employee);

        Employee Update(Employee employeeChanges);

        Employee? Delete(int id);

        IEnumerable<Department> GEtAllDepartment();
    }
}
