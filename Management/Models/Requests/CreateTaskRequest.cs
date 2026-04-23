namespace Management.Models.Requests
{
    public class CreateTaskRequest
    {
        public string TaskName { get; set; } = null!;

        public string TaskStatus { get; set; } = null!;

        public Guid ProjectId { get; set; }
    }
}
