namespace Management.Models.Requests
{
    public class CreateProjectRequest
    {
        public string ProjectName { get; set; } = null!;

        public string? Review { get; set; }

        public string? Status { get; set; }
    }
}
