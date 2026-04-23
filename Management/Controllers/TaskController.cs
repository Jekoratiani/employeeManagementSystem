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
    public class TaskController(ITaskService taskService) : ControllerBase
    {

        [HttpPost]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> CreateTask([FromQuery] CreateTaskRequest request)
        {
            return Ok(await taskService.CreateTask(request));
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> GetAllTasks()
        {
            return Ok(await taskService.GetAllTasks());
        }

        [HttpGet("{Id}")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> GetTaskById(Guid Id)
        {
            return Ok(await taskService.GetTaskById(Id));
        }

        [HttpDelete]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> DeleteTask(Guid Id)
        {
            await taskService.DeleteTask(Id);
            return Ok("successfully deleted");
        }

        [HttpPost("Assing participant")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> AssingParticipant([FromQuery] TaskParticipantRequest request)
        {
            await taskService.AssignParticipant(request);
            return Ok("Participant was added to the task");
        }


        [HttpDelete("Remove participant")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> RemoveParticipant([FromQuery] TaskParticipantRequest request)
        {
            await taskService.RemoveParticipant(request);
            return Ok("Successfully Removed");
        }

        [HttpPut("Change status")]
        [Authorize(Roles = "Manager")]

        public async Task<TaskResponse> UpdateProject(Guid Id, [FromQuery] UpdateTaskStatusRequest request)
        {
            return await taskService.UpdateTaskStatus(Id, request);
        }
    }
}
