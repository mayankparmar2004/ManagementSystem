  
namespace ManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
      
        public string Name { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public bool IsDeleted { get; set; }
    }
}