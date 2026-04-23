using Management.Models.Requests;
using Management.Models.Responses;
using ProjectManagement.Models.Requests;
using ProjectManagement.Models.Responses;

namespace Management.services
{
    public interface IProjectService
    {
        Task<ProjectResponse> CreateProject(CreateProjectRequest request);
        Task<List<ProjectResponse>> GetAllProjects();
        Task<ProjectResponse> GetProjectById(Guid id);
        Task RemoveParticipant(ProjectParticipantRequest request);
        Task DeleteProject(Guid id);
        Task AssignParticipant(ProjectParticipantRequest request);
        public Task<ProjectResponse> UpdateProject(Guid Id, UpdateProjecRequest request);

    }
}
