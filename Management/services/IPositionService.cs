using Management.Models.Requests;
using Management.Models.Responses;

namespace Management.services
{
    public interface IPositionService
    {
        Task<PositionResponse> CreatePosition(AddPositionRequest request);
        Task<List<PositionResponse>> GetAllPositions();
        Task<PositionResponse> GetPositionById(Guid id);
        Task RemovePosition(EmployeePositionRequest request);
        Task DeletePosition(Guid id);
        Task AssignPossition(EmployeePositionRequest request);

    }
}
