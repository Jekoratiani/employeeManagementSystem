using Management.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Models;
using ProjectManagement.Models.request;
using ProjectManagement.Models.Requests;
using ProjectManagement.Models.Responses;
using ProjectManagement.services;


namespace ProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService employeeService, ICurentEmployeeService curentEmployeeService) : ControllerBase
    {

        [HttpPost("Register")]
        public async Task<ActionResult> Register([FromQuery] RegisterEmployeeRequest request)
        {
            return Ok(await employeeService.RegisterEmployee(request));
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromQuery] AuthEmployeeRequest auth)
        {
            return Ok(await employeeService.LoginEmployee(auth));

        }

        [HttpGet]
        [Authorize(Roles = "Admin,Mamasaxlisi")]
        public async Task<ActionResult<EmployeeResponse>> GetAllUsers()
        {
            return Ok(await employeeService.GetAllEmployees());
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeResponse>> DeleteUser(Guid id)
        {

            await employeeService.DeleteEmployee(id);
            return Ok("successfully deleted");
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult> GetEmployeeById(Guid id)
        {
            return Ok(await employeeService.GetEmployeeById(id));
        }

        [HttpPut]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<ActionResult<EmployeeResponse>> UpdateEmployee(Guid Id, [FromQuery] UpdateEmployeeRequest request)
        {
            return Ok(await employeeService.UpdateEmployee(Id, request));
        }

        [HttpGet("by-position/{positionId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetEmployeesByPosition(Guid positionId)
        {
            var result = await employeeService.GetEmployeesByPosition(positionId);
            return Ok(result);
        }
    }
}
