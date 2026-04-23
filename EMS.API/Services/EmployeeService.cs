using EMS.API.DTOs;
using EMS.API.Models;
using EMS.API.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Services;

public class EmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<EmployeeResponseDto>> GetEmployeesAsync(EmployeeQueryParams queryParams)
    {
        var query = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var search = queryParams.Search.ToLower();
            query = query.Where(e =>
                (e.FirstName + " " + e.LastName).ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Department))
        {
            query = query.Where(e => e.Department == queryParams.Department);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            query = query.Where(e => e.Status == queryParams.Status);
        }

        var totalCount = await query.CountAsync();
        var pageSize = queryParams.PageSize > 100 ? 100 : queryParams.PageSize;
        var employees = await query
            .Skip((queryParams.Page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var employeeDtos = employees.Select(e => new EmployeeResponseDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email,
            Phone = e.Phone,
            Department = e.Department,
            Designation = e.Designation,
            Salary = e.Salary,
            JoinDate = e.JoinDate,
            Status = e.Status
        });

        return new PagedResult<EmployeeResponseDto>
        {
            Data = employeeDtos,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = pageSize
        };
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return null;

        return new EmployeeResponseDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Department = employee.Department,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            Status = employee.Status
        };
    }

    public async Task<EmployeeResponseDto> CreateAsync(EmployeeRequestDto request)
    {
        var employee = new Employee
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Department = request.Department,
            Designation = request.Designation,
            Salary = request.Salary,
            JoinDate = request.JoinDate,
            Status = request.Status
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return new EmployeeResponseDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Department = employee.Department,
            Designation = employee.Designation,
            Salary = employee.Salary,
            JoinDate = employee.JoinDate,
            Status = employee.Status
        };
    }

    public async Task<EmployeeResponseDto?> UpdateAsync(int id, EmployeeRequestDto request)
    {
        var existing = await _context.Employees.FindAsync(id);
        if (existing == null) return null;

        existing.FirstName = request.FirstName;
        existing.LastName = request.LastName;
        existing.Email = request.Email;
        existing.Phone = request.Phone;
        existing.Department = request.Department;
        existing.Designation = request.Designation;
        existing.Salary = request.Salary;
        existing.JoinDate = request.JoinDate;
        existing.Status = request.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new EmployeeResponseDto
        {
            Id = existing.Id,
            FirstName = existing.FirstName,
            LastName = existing.LastName,
            Email = existing.Email,
            Phone = existing.Phone,
            Department = existing.Department,
            Designation = existing.Designation,
            Salary = existing.Salary,
            JoinDate = existing.JoinDate,
            Status = existing.Status
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var employees = await _context.Employees.ToListAsync();

        var total = employees.Count();
        var active = employees.Count(e => e.Status == "Active");
        var inactive = employees.Count(e => e.Status == "Inactive");
        var departments = employees.Select(e => e.Department).Distinct().Count();

        var deptBreakdown = employees
            .GroupBy(e => e.Department)
            .ToDictionary(
                g => g.Key,
                g => new DepartmentBreakdownDto
                {
                    Count = g.Count(),
                    Percentage = total > 0 ? (double)g.Count() / total * 100 : 0
                }
            );

        var recent = employees
            .OrderByDescending(e => e.CreatedAt)
            .Take(5)
            .Select(e => new RecentEmployeeDto
            {
                Id = e.Id,
                FullName = $"{e.FirstName} {e.LastName}",
                Department = e.Department,
                Designation = e.Designation,
                Status = e.Status
            });

        return new DashboardSummaryDto
        {
            TotalEmployees = total,
            ActiveEmployees = active,
            InactiveEmployees = inactive,
            TotalDepartments = departments,
            DepartmentBreakdown = deptBreakdown,
            RecentEmployees = recent.ToList()
        };
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var query = _context.Employees.Where(e => e.Email == email);
        if (excludeId.HasValue)
        {
            query = query.Where(e => e.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }
}