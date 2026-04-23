using Management.Models.Responses;
using Microsoft.AspNetCore.Authentication.OAuth;
using ProjectManagement.Models.request;
using ProjectManagement.Models.Requests;
using ProjectManagement.Models.Responses;

namespace ProjectManagement.services
{
    public interface IEmployeeService
    {
        public Task<EmployeeResponse> RegisterEmployee(RegisterEmployeeRequest request);

        public Task<List<EmployeeResponse>> GetAllEmployees();

        public Task<EmployeeResponse> UpdateEmployee(Guid Id,UpdateEmployeeRequest request);

        public Task DeleteEmployee(Guid Id);

        public Task<string> LoginEmployee(AuthEmployeeRequest request);

        public Task<EmployeeResponse> GetEmployeeById(Guid id);

        public Task<List<EmployeeResponse>> GetEmployeesByPosition(Guid positionId);
    }
}
