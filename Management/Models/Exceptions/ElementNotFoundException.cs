namespace ProjectManagement.Models.Exceptions
{
    public sealed class ElementNotFoundException(string message): Exception(message)
    {
    }
}
