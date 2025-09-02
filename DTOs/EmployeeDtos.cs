//namespace ASPCoreWebAPICRUD.DTOs
//{
//    public class EmployeeDtos
//    {
//    }
//}
using System.ComponentModel.DataAnnotations;

namespace ASPCoreWebAPICRUD.DTOs
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150)]
        public string Email { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string? Department { get; set; }

        [Range(1000, 200000, ErrorMessage = "Salary must be between 1,000 and 200,000")]
        public decimal? Salary { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateEmployeeDto : CreateEmployeeDto
    {
        [Required]
        public int Id { get; set; }
    }
}
