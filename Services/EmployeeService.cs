using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Services
{
    public static class EmployeeService
    {
        private static List<Employee> Employees = new()
        {
            new Employee { Id = 1, Name = "John", Department = "IT", Salary = 50000 }
        };

        public static List<Employee> GetAll() => Employees;

        public static void Add(Employee employee)
        {
            employee.Id = Employees.Max(e => e.Id) + 1;
            Employees.Add(employee);
        }
    }
}
