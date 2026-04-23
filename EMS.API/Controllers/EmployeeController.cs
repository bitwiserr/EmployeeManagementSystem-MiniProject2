using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMS.API.DTOs;
using EMS.API.Services;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeesController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Viewer")]
    public async Task<ActionResult<PagedResult<EmployeeResponseDto>>> GetEmployees([FromQuery] EmployeeQueryParams queryParams)
    {
        var result = await _employeeService.GetEmployeesAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin,Viewer")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard()
    {
        var result = await _employeeService.GetDashboardSummaryAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Viewer")]
    public async Task<ActionResult<EmployeeResponseDto>> GetEmployee(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null) return NotFound();
        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeResponseDto>> CreateEmployee([FromBody] EmployeeRequestDto request)
    {
        if (await _employeeService.EmailExistsAsync(request.Email))
        {
            return Conflict(new { field = "email", message = "Email already exists" });
        }

        var employee = await _employeeService.CreateAsync(request);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeResponseDto>> UpdateEmployee(int id, [FromBody] EmployeeRequestDto request)
    {
        if (await _employeeService.EmailExistsAsync(request.Email, id))
        {
            return Conflict(new { field = "email", message = "Email already exists" });
        }

        var employee = await _employeeService.UpdateAsync(id, request);
        if (employee == null) return NotFound();
        return Ok(employee);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var deleted = await _employeeService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return Ok(new { message = "Employee deleted successfully" });
    }
}