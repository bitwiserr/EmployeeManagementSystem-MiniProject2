using EMS.API.Models;

namespace EMS.API.Interfaces;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> AddAsync(Employee employee);
    Task<Employee?> UpdateAsync(int id, Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<int> GetTotalCountAsync();
    Task<IEnumerable<Employee>> GetPagedAsync(int skip, int take);
    Task<IEnumerable<Employee>> GetFilteredAsync(string? search, string? department, string? status, string sortBy, string sortDir);
    Task<int> GetFilteredCountAsync(string? search, string? department, string? status);
}