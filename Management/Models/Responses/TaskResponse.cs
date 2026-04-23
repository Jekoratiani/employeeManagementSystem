namespace Management.Models.Responses
{
    public class TaskResponse
    {
        public Guid Id { get; set; }

        public string TaskName { get; set; } = null!;

        public string TaskStatus { get; set; } = null!;

        public Guid ProjectId { get; set; }
    }
}
