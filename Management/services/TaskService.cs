using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models.Exceptions;


namespace Management.services
{
    public class TaskService(EmployeeManagementSystemContext context, IMapper mapper) : ITaskService
    {
        public async Task AssignParticipant(TaskParticipantRequest request)
        {
            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var taskExists = await context.TaskItems.AnyAsync(t => t.Id == request.TaskId);
            if (!taskExists)
                throw new ElementNotFoundException($"Task with id {request.TaskId} was not found.");

            var alreadyAssigned = await context.TaskParticipants
                .AnyAsync(tp => tp.EmployeeId == request.EmployeeId && tp.TaskId == request.TaskId);

            if (alreadyAssigned)
                throw new ConflictException("This Task is already assigned to the Employee.");

            context.TaskParticipants.Add(new TaskParticipant
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                TaskId = request.TaskId
            });

            await context.SaveChangesAsync();
        }

        public async Task<TaskResponse> CreateTask(CreateTaskRequest request)
        {
            if (await context.TaskItems.AnyAsync(t => t.TaskName == request.TaskName))
                throw new ConflictException($"Task with Name '{request.TaskName}' already exists");

            var task = mapper.Map<TaskItem>(request);

            context.TaskItems.Add(task);
            await context.SaveChangesAsync();

            return mapper.Map<TaskResponse>(task);
        }

        public async Task DeleteTask(Guid id)
        {
            var task = await context.TaskItems.FindAsync(id)
               ?? throw new ElementNotFoundException($"Task with id {id} not found");

            context.TaskItems.Remove(task);

            await context.SaveChangesAsync();
        }

        public async Task<List<TaskResponse>> GetAllTasks()
        {
            var task = await context.TaskItems.ToListAsync();

            return mapper.Map<List<TaskResponse>>(task);
        }

        public async Task<TaskResponse> GetTaskById(Guid id)
        {
            var task = await context.TaskItems
               .FirstOrDefaultAsync(t => t.Id == id)
               ?? throw new ElementNotFoundException($"Task with id {id} not found");

            return mapper.Map<TaskResponse>(task);
        }

        public async Task RemoveParticipant(TaskParticipantRequest request)
        {
            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var taskExists = await context.TaskItems.AnyAsync(t => t.Id == request.TaskId);
            if (!taskExists)
                throw new ElementNotFoundException($"Task with id {request.TaskId} was not found.");

            var taskParticipant = await context.TaskParticipants
              .FirstOrDefaultAsync(tp => tp.EmployeeId == request.EmployeeId && tp.TaskId == request.TaskId)
              ?? throw new ElementNotFoundException($"Employee with id {request.EmployeeId} is not assigned to task with id {request.TaskId}");

            context.TaskParticipants.Remove(taskParticipant);

            await context.SaveChangesAsync();
        }

        public async Task<TaskResponse> UpdateTaskStatus(Guid Id, UpdateTaskStatusRequest request)
        {
            var task = await context.TaskItems.FindAsync(Id)
               ?? throw new ElementNotFoundException($"Task with id {Id} not found");

            mapper.Map(request, task);

            await context.SaveChangesAsync();

            return mapper.Map<TaskResponse>(task);
        }
    }
}
