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
    public class ProjectController(IProjectService projectService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> CreateProject([FromQuery]CreateProjectRequest request)
        {
            return Ok(await projectService.CreateProject(request));
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> GetAllProjects()
        {
            return Ok(await projectService.GetAllProjects());
        }

        [HttpGet("{Id}")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> GetProjectById(Guid Id)
        {
            return Ok(await projectService.GetProjectById(Id));
        }

        [HttpDelete]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> DeleteProject(Guid Id)
        {
            await projectService.DeleteProject(Id);
            return Ok("successfully deleted");
        }

        [HttpPost("Assing participant")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> AssingParticipant([FromQuery] ProjectParticipantRequest request)
        {
            await projectService.AssignParticipant(request);
            return Ok("Participant was added to the project");
        }


        [HttpDelete("Remove participant")]
        [Authorize(Roles = "Manager")]

        public async Task<ActionResult> RemoveParticipant([FromQuery]ProjectParticipantRequest request)
        {
            await projectService.RemoveParticipant(request);
            return Ok("Successfully Removed");
        }

        [HttpPut("Change status")]
        [Authorize(Roles = "Manager")]

        public async Task<ProjectResponse> UpdateProject(Guid Id, [FromQuery] UpdateProjecRequest request)
        {
            return await projectService.UpdateProject(Id, request);
        }



    }
}
