using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;


namespace Management.Mappings
{
    public class TaskMappings : Profile
    {
        public TaskMappings()
        {
            CreateMap<CreateTaskRequest, TaskItem >();
            CreateMap<TaskItem, TaskResponse>();
            CreateMap<TaskParticipantRequest, TaskParticipant>();
            CreateMap<UpdateTaskStatusRequest, TaskItem>();
        }
    }
}
