using Employee_Management_System.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Employee_Management_System.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task AddAsync(Employee emp);
        Task UpdateAsync(Employee emp);
        Task DeleteAsync(int id);
    }
}
