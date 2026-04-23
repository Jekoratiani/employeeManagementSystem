using AutoMapper;
using ProjectManagement.Models;
using ProjectManagement.Models.request;
using ProjectManagement.Models.Responses;
using Microsoft.Identity.Client;
using ProjectManagement.Models.Requests;
using Management.Models;


namespace ProjectManagement.Mappings
{
    
    public class employeeMappers:Profile
    {
        public employeeMappers()
        {
            CreateMap<Employee, EmployeeResponse>();
            CreateMap<RegisterEmployeeRequest, Employee>();
            CreateMap<UpdateEmployeeRequest, Employee>();
        }
    }
}
