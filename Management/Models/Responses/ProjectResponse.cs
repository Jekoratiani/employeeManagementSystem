namespace Management.Models.Responses
{
    public class ProjectResponse
    {
        public Guid Id { get; set; }

        public string ProjectName { get; set; } = null!;

        public string? Review { get; set; }

        public string? Status { get; set; }
    }
}
