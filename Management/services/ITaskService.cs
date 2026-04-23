using Management.Models.Requests;
using Management.Models.Responses;

namespace Management.services
{
    public interface ITaskService
    {
        Task<TaskResponse> CreateTask(CreateTaskRequest request);
        Task<List<TaskResponse>> GetAllTasks();
        Task<TaskResponse> GetTaskById(Guid id);
        Task RemoveParticipant(TaskParticipantRequest request);
        Task DeleteTask(Guid id);
        Task AssignParticipant(TaskParticipantRequest request);
        public Task<TaskResponse> UpdateTaskStatus(Guid Id, UpdateTaskStatusRequest request);
    }
}
