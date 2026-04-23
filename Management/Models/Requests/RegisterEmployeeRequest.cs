using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Models.request
{
    public class RegisterEmployeeRequest

    {
        [Required(ErrorMessage = "This bar can not be empty")]
        [StringLength(50, MinimumLength = 2)]
        public string EmployeeName { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 6)]
        public string EmployeePassword { get; set; } = null!;

        [Required(ErrorMessage = "Please enter your Email")]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
