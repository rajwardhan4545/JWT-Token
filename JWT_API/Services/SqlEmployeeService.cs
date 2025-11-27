using JWT_API.Models;
using JWT_API.Repository;
using Microsoft.EntityFrameworkCore;
using System.CodeDom;

namespace JWT_API.Services
{
    public class SqlEmployeeService : IEmployeeService
    {
        private readonly AppDataContext context;

        public SqlEmployeeService(AppDataContext context)
        {
            this.context = context;
        }

        public Employee Add(Employee employee)
        {
            context.Employee.Add(employee);
            context.SaveChanges();
            return employee;
        }

        public Employee? Delete(int id)
        {
            Employee? employee = context.Employee.Find(id);

            if(employee!=null)
            {
                context.Employee.Remove(employee);
                context.SaveChanges();
            }
            return employee;
        }

        public IEnumerable<Department> GEtAllDepartment()
        {
            
            return context.Department;
        }

        public Employee? GetEmployee(int id)
        {
            return context.Employee.FirstOrDefault(m => m.Id == id);
        }

        public IEnumerable<Employee> GetAllEmployee()
        {
            return context.Employee.Include(dpt => dpt.Department).ToList();
        }

        public Employee Update(Employee employeeChanges)
        {
            Employee? e1 = context.Employee.FirstOrDefault(m => m.Id == employeeChanges.Id);

            context.Entry(e1).State = EntityState.Detached;

            context.Update(employeeChanges);

            context.SaveChanges();

            return employeeChanges;

        }
    }
}
