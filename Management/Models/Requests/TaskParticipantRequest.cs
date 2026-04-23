namespace Management.Models.Requests
{
    public class TaskParticipantRequest
    {
        public Guid TaskId { get; set; }

        public Guid EmployeeId { get; set; }
    }
}
