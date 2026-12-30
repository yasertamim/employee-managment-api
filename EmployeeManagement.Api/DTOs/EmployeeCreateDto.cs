using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs
{
    public class EmployeeCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]

        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;
        [Required]
        [Range(0.01, 10000000)]
        public decimal Salary { get; set; }
    }
}
