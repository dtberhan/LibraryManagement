using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Service;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext context;
        public EmployeeRepository(AppDbContext _context) 
        {
            context = _context;
        }

        public Task<Employee>? Add(Employee employee)
        {
            try
            {
                if (employee != null)
                {
                    context.Employees.Add(employee);
                    context.SaveChanges();
                    return Task.FromResult(employee);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return (Task<Employee>)Task.FromException(ex);
            }
            
        }

        public Task<bool> Delete(int id)
        {
            var employee = context.Employees.FirstOrDefault(x=> x.EmployeeId == id);
            if (employee != null)
            {
                context.Employees.Remove(employee);
                context.SaveChanges();
                return Task.FromResult(true);
            }
            else
            {
                return Task.FromResult(false);
            }
        }

        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await context.Employees.ToListAsync();
            
        }

        public async Task<Employee?> GetById(int id)
        {
            return await context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == id);
            
        }

        public async Task<Employee?> Update(Employee employee, int id)
        {
            var emp = await context.Employees.FirstOrDefaultAsync(x=> x.EmployeeId == id);
            if (emp != null) 
            {
                emp.FirstName = employee.FirstName;
                emp.LastName = employee.LastName;
                emp.Email = employee.Email;
                emp.Mobile = employee.Mobile;
                emp.Street = employee.Street;
                emp.City = employee.City;
                emp.State = employee.State;
                emp.DepId = employee.DepId;
                emp.Active = employee.Active;
                context.Employees.Update(emp);
                context.SaveChanges();
                return emp;
            }
            else
            {
                return null;
            }
        }
    }
}
