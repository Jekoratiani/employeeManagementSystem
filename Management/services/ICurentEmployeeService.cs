namespace Management.services
{
    public interface ICurentEmployeeService
    {
        Guid EmployeeId { get; }
        List<string> EmployeePositions { get; }
    }
}
