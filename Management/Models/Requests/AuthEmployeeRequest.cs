using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Models.Requests
{
    public class AuthEmployeeRequest
    {
        [Required(ErrorMessage = "Please enter your Email")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 6)]
        public string EmployeePassword { get; set; } = null!;
    }
}
