namespace Management.Models.Requests
{
    public class EmployeePositionRequest
    {
        public required Guid EmployeeId { get; set; }

        public required Guid PositionId { get; set; }
    }
}
