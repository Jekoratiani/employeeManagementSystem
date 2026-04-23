namespace Management.Models.Requests
{
    public class ProjectParticipantRequest
    {
        public Guid EmployeeId { get; set; }

        public Guid ProjectId { get; set; }
    }
}
