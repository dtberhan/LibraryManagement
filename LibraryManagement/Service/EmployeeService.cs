using LibraryManagement.Models;
using LibraryManagement.Repository;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManagement.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            this.repo = repo;
        }
        public async Task<Employee> Add(Employee employee)
        {  
                return await repo.Add(employee); 
           
        }

        public async Task<bool> Delete(int id)
        {
            return await repo.Delete(id);
        }

        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await repo.GetAll();
        }

        public async Task<Employee?> GetById(int id)
        {
            return await repo.GetById(id);
        }


        public async Task<Employee> Update(Employee employee, int id)
        {
            return await repo.Update(employee, id);
        }
    }
}
