using AutoMapper;
using Management.Models;
using Management.Models.Requests;
using Management.Models.Responses;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models.Exceptions;

namespace Management.services
{
    public class PositionService(EmployeeManagementSystemContext context, IMapper mapper) : IPositionService
    {
        public async Task AssignPossition(EmployeePositionRequest request)
        {

            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var positionExists = await context.Positions.AnyAsync(p => p.Id == request.PositionId);
            if (!positionExists)
                throw new ElementNotFoundException($"Position with id {request.PositionId} was not found.");

            var alreadyAssigned = await context.EmployeePositions
                .AnyAsync(ep => ep.EmployeeId == request.EmployeeId && ep.PositionId == request.PositionId);

            if (alreadyAssigned)
                throw new ConflictException("This position is already assigned to the Employee.");

            context.EmployeePositions.Add(new EmployeePosition
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                PositionId = request.PositionId
            });

            await context.SaveChangesAsync();
        }

        public async Task<PositionResponse> CreatePosition(AddPositionRequest request)
        {
            if (await context.Positions.AnyAsync(p => p.PositionName == request.PositionName))
                throw new ConflictException($"Position with Name '{request.PositionName}' already exists");

            var position = mapper.Map<Position>(request);

            context.Positions.Add(position);
            await context.SaveChangesAsync();

            return mapper.Map<PositionResponse>(position);
        }

        public async Task DeletePosition(Guid id)
        {
            var position = await context.Positions.FindAsync(id)
               ?? throw new ElementNotFoundException($"Position with id {id} not found");

            context.Positions.Remove(position);

            await context.SaveChangesAsync();
        }

        public async Task<List<PositionResponse>> GetAllPositions()
        {
            var positions = await context.Positions.ToListAsync();

            return mapper.Map<List<PositionResponse>>(positions);

        }

        public async Task<PositionResponse> GetPositionById(Guid id)
        {
            var position = await context.Positions
               .FirstOrDefaultAsync(p => p.Id == id)
               ?? throw new ElementNotFoundException($"Position with id {id} not found");

            return mapper.Map<PositionResponse>(position);
        }

        public async Task RemovePosition(EmployeePositionRequest request)
        {
            var userExists = await context.Employees.AnyAsync(e => e.Id == request.EmployeeId);
            if (!userExists)
                throw new ElementNotFoundException($"Employee with id {request.EmployeeId} was not found.");

            var positionExists = await context.Positions.AnyAsync(p => p.Id == request.PositionId);
            if (!positionExists)
                throw new ElementNotFoundException($"Position with id {request.PositionId} was not found.");

            var employeePosition = await context.EmployeePositions
                .FirstOrDefaultAsync(ep => ep.EmployeeId == request.EmployeeId && ep.PositionId == request.PositionId)
                ?? throw new ElementNotFoundException($"Employee with id {request.EmployeeId} is not assigned to position with id {request.PositionId}");

            context.EmployeePositions.Remove(employeePosition);

            await context.SaveChangesAsync();
        }
    }
}
