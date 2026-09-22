using Microsoft.AspNetCore.Mvc;
using ManagementSystem.Dto.Requests;
using ManagementSystem.Services;
using ManagementSystem.Core.BaseDto;
using ManagementSystem.Dto.Responses;
using Microsoft.EntityFrameworkCore;
using ManagementSystem.Data;

namespace ManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(
    CreateEmployeeRequestDto request)
    {
        var response = await _employeeService.CreateEmployeeAsync(request);

        return StatusCode(201, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEmployees()
    {
        var response = await _employeeService.GetAllEmployeesAsync();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var response = await _employeeService.GetEmployeeByIdAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var response = await _employeeService.DeleteEmployeeAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(
    int id,
    UpdateEmployeeRequestDto request)
    {
        var response = await _employeeService.UpdateEmployeeAsync(id, request);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpGet("deleted")]
    public async Task<IActionResult> GetDeletedEmployees()
    {
        var response = await _employeeService.GetDeletedEmployeesAsync();

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> RestoreEmployee(int id)
    {
        var response = await _employeeService.RestoreEmployeeAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }
}