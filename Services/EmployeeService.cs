using Employee_Management_System.Interfaces;
using Employee_Management_System.Models;

namespace Employee_Management_System.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Employee>> GetAllAsync() => _repository.GetAllAsync();

        public Task<Employee> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

        public Task AddAsync(Employee emp) => _repository.AddAsync(emp);

        public Task UpdateAsync(Employee emp) => _repository.UpdateAsync(emp);

        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
