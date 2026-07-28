using CrudOp.Models;

namespace CrudOp.Data
{
    public class EmployeeRepository
    {
        private readonly List<Employee> _employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Tasbiha",
                Department = "IT",
                Salary = 60000
            },
            new Employee
            {
                Id = 2,
                Name = "Tahareem",
                Department = "HR",
                Salary = 50000
            }
        };

        public List<Employee> GetAll()
        {
            return _employees;
        }

        public Employee? GetById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public Employee Add(Employee employee)
        {
            employee.Id = _employees.Max(e => e.Id) + 1;
            _employees.Add(employee);
            return employee;
        }

        public bool Update(int id, Employee employee)
        {
            var existing = GetById(id);

            if (existing == null)
                return false;

            existing.Name = employee.Name;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;

            return true;
        }

        public bool Delete(int id)
        {
            var employee = GetById(id);

            if (employee == null)
                return false;

            _employees.Remove(employee);

            return true;
        }
    }
}