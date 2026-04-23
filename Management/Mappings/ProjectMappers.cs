using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;

namespace Management.Mappings
{
    public class ProjectMappers:Profile
    {
        public ProjectMappers()
        {
            CreateMap<CreateProjectRequest, Project>();
            CreateMap<Project, ProjectResponse>();
            CreateMap<ProjectParticipantRequest, ProjectParticipant>();
            CreateMap<UpdateProjecRequest, Project>();
        }
    }
}
