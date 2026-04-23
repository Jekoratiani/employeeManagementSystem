namespace ProjectManagement.Models.Responses
{
    public class EmployeeResponse
    {
        public Guid Id { get; set; }

        public string EmployeeName { get; set; } = null!;

        public string EmployeePassword { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Token { get; set; }
    }
}
