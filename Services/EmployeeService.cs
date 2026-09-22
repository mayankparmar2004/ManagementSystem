using ManagementSystem.Data;
using ManagementSystem.Dto.Responses;
using Microsoft.EntityFrameworkCore;
using ManagementSystem.Core.BaseDto;
using ManagementSystem.Dto.Requests;
using ManagementSystem.Models;

namespace ManagementSystem.Services;

public class EmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponseDto<EmployeeResponseDto>> CreateEmployeeAsync(
    CreateEmployeeRequestDto request)
    {
        var employee = new Employee
        {
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            Salary = request.Salary
        };

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();

        return new ApiResponseDto<EmployeeResponseDto>
        {
            Success = true,
            Message = "Employee created successfully.",
            Data = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                LastName = employee.LastName,
                Email = employee.Email,
                Salary = employee.Salary
            }
        };
    }

    public async Task<ApiResponseDto<List<EmployeeResponseDto>>> GetAllEmployeesAsync()
    {
        var employees = await _context.Employees
            .Where(e => !e.IsDeleted)
            .Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary
            })
            .ToListAsync();

        if (employees.Count == 0)
        {
            return new ApiResponseDto<List<EmployeeResponseDto>>
            {
                Success = false,
                Message = "No employees found.",
                Data = null
            };
        }

        return new ApiResponseDto<List<EmployeeResponseDto>>
        {
            Success = true,
            Message = "Employees retrieved successfully.",
            Data = employees
        };
    }

    public async Task<ApiResponseDto<EmployeeResponseDto>> GetEmployeeByIdAsync(int id)
    {
        var employee = await _context.Employees
            .Where(e => e.Id == id && !e.IsDeleted)
            .Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary
            })
            .FirstOrDefaultAsync();

        if (employee == null)
        {
            return new ApiResponseDto<EmployeeResponseDto>
            {
                Success = false,
                Message = "Employee not found.",
                Data = null
            };
        }

        return new ApiResponseDto<EmployeeResponseDto>
        {
            Success = true,
            Message = "Employee retrieved successfully.",
            Data = employee
        };
    }

    public async Task<ApiResponseDto<object?>> DeleteEmployeeAsync(int id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

        if (employee == null)
        {
            return new ApiResponseDto<object?>
            {
                Success = false,
                Message = "Employee not found.",
                Data = null
            };
        }

        employee.IsDeleted = true;

        await _context.SaveChangesAsync();

        return new ApiResponseDto<object?>
        {
            Success = true,
            Message = "Employee deleted successfully.",
            Data = null
        };
    }

    public async Task<ApiResponseDto<EmployeeResponseDto>> UpdateEmployeeAsync(
    int id,
    UpdateEmployeeRequestDto request)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

        if (employee == null)
        {
            return new ApiResponseDto<EmployeeResponseDto>
            {
                Success = false,
                Message = "Employee not found.",
                Data = null
            };
        }

        employee.Name = request.Name;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.Salary = request.Salary;

        await _context.SaveChangesAsync();

        return new ApiResponseDto<EmployeeResponseDto>
        {
            Success = true,
            Message = "Employee updated successfully.",
            Data = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                LastName = employee.LastName,
                Email = employee.Email,
                Salary = employee.Salary
            }
        };
    }

    public async Task<ApiResponseDto<List<EmployeeResponseDto>>> GetDeletedEmployeesAsync()
    {
        var employees = await _context.Employees
            .Where(e => e.IsDeleted)
            .Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary
            })
            .ToListAsync();

        if (employees.Count == 0)
        {
            return new ApiResponseDto<List<EmployeeResponseDto>>
            {
                Success = false,
                Message = "No deleted employees found.",
                Data = null
            };
        }

        return new ApiResponseDto<List<EmployeeResponseDto>>
        {
            Success = true,
            Message = "Deleted employees retrieved successfully.",
            Data = employees
        };
    }

    public async Task<ApiResponseDto<EmployeeResponseDto>> RestoreEmployeeAsync(int id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id && e.IsDeleted);

        if (employee == null)
        {
            return new ApiResponseDto<EmployeeResponseDto>
            {
                Success = false,
                Message = "Deleted employee not found.",
                Data = null
            };
        }

        employee.IsDeleted = false;

        await _context.SaveChangesAsync();



        return new ApiResponseDto<EmployeeResponseDto>
        {
            Success = true,
            Message = "Employee restored successfully.",
            Data = new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                LastName = employee.LastName,
                Email = employee.Email,
                Salary = employee.Salary
            }
        };


    }
}

