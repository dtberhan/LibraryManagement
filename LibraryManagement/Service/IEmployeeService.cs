using LibraryManagement.Models;

namespace LibraryManagement.Service
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAll();
        Task<Employee?> GetById(int id);
        Task<Employee> Add(Employee employee);
        Task<Employee> Update(Employee employee, int id);
        Task<bool> Delete(int id);
    }
}
