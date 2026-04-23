using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models.Exceptions;
using ProjectManagement.Models.Responses;

namespace Management.services
{
    public class ProjectService(EmployeeManagementSystemContext context,IMapper mapper) : IProjectService
    {
        public async Task AssignParticipant(ProjectParticipantRequest request)
        {
            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var projectExists = await context.Projects.AnyAsync(p => p.Id == request.ProjectId);
            if (!projectExists)
                throw new ElementNotFoundException($"Project with id {request.ProjectId} was not found.");

            var alreadyAssigned = await context.ProjectParticipants
                .AnyAsync(pp => pp.EmployeeId == request.EmployeeId && pp.ProjectId == request.ProjectId);

            if (alreadyAssigned)
                throw new ConflictException("This project is already assigned to the Employee.");

            context.ProjectParticipants.Add(new ProjectParticipant
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                ProjectId = request.ProjectId
            });

            await context.SaveChangesAsync();
        }

        public async Task<ProjectResponse> CreateProject(CreateProjectRequest request)
        {
            if (await context.Projects.AnyAsync(p => p.ProjectName == request.ProjectName))
                throw new ConflictException($"Project with Name '{request.ProjectName}' already exists");

            var project = mapper.Map<Project>(request);

            context.Projects.Add(project);
            await context.SaveChangesAsync();

            return mapper.Map<ProjectResponse>(project);
        }

        public async Task DeleteProject(Guid id)
        {

            var project = await context.Projects.FindAsync(id)
               ?? throw new ElementNotFoundException($"Project with id {id} not found");

            context.Projects.Remove(project);

            await context.SaveChangesAsync();
        }

        public async Task<List<ProjectResponse>> GetAllProjects()
        {
            var project = await context.Projects.ToListAsync();

            return mapper.Map<List<ProjectResponse>>(project);
        }

        public async Task<ProjectResponse> GetProjectById(Guid id)
        {
            var project = await context.Projects
               .FirstOrDefaultAsync(p => p.Id == id)
               ?? throw new ElementNotFoundException($"Project with id {id} not found");

            return mapper.Map<ProjectResponse>(project);
        }

        public async Task RemoveParticipant(ProjectParticipantRequest request)
        {
            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var projectExists = await context.Projects.AnyAsync(p => p.Id == request.ProjectId);
            if (!projectExists)
                throw new ElementNotFoundException($"Project with id {request.ProjectId} was not found.");

            var projecParticipant = await context.ProjectParticipants
              .FirstOrDefaultAsync(pp => pp.EmployeeId == request.EmployeeId && pp.ProjectId == request.ProjectId)
              ?? throw new ElementNotFoundException($"Employee with id {request.EmployeeId} is not assigned to project with id {request.ProjectId}");

            context.ProjectParticipants.Remove(projecParticipant);

            await context.SaveChangesAsync();

        }

        public async Task<ProjectResponse> UpdateProject(Guid Id, UpdateProjecRequest request)
        {
            var project = await context.Projects.FindAsync(Id)
               ?? throw new ElementNotFoundException($"Project with id {Id} not found");

            mapper.Map(request, project);

            await context.SaveChangesAsync();

            return mapper.Map<ProjectResponse>(project);
        }
    }
}
