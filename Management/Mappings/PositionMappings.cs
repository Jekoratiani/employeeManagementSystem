using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;
using Microsoft.Identity.Client;
using ProjectManagement.Models;
using ProjectManagement.Models.request;
using ProjectManagement.Models.Requests;
using ProjectManagement.Models.Responses;

namespace Management.Mappings
{
    public class PositionMappings : Profile
    {
        public PositionMappings()
        {
            CreateMap<AddPositionRequest, Position>();
            CreateMap<Position, PositionResponse>();
            CreateMap<EmployeePositionRequest, EmployeePosition>();
        }
    }
}
