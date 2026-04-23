using Management.Models.Requests;
using Management.Models.Responses;
using Management.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController(IPositionService positionService,ICurentEmployeeService curentEmployeeService) : ControllerBase
    {
        [HttpPost("CreatePosition")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AddPosition([FromQuery]AddPositionRequest request)
        {

            return Ok(await positionService.CreatePosition(request));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult> GetAllPositions()
        {
            return Ok(await positionService.GetAllPositions());
        }

        [HttpGet("{Id}")]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult> GetPositionById(Guid Id)
        {
            return Ok(await positionService.GetPositionById(Id));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PositionResponse>> DeletePosition(Guid id)
        {
            

            await positionService.DeletePosition(id);
            return Ok("successfully deleted");
        }

        [HttpPost("AssignPossition")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AssignPossition([FromQuery] EmployeePositionRequest request)
        {
            

            await positionService.AssignPossition(request);
            return Ok("Position updated");

        }

        [HttpDelete("RemovePosition")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RemovePosition([FromQuery] EmployeePositionRequest request)
        {
            

            await positionService.RemovePosition(request);
            return Ok("Successfully Removed");
        }

    }
}
