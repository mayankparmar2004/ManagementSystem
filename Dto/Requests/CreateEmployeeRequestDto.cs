using System.ComponentModel.DataAnnotations;

namespace ManagementSystem.Dto.Requests;

public class CreateEmployeeRequestDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public decimal Salary { get; set; }
}