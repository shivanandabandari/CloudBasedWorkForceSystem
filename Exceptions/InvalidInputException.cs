namespace EmployeeManagementSystem.Exceptions
{
    public class InvalidInputException : Exception
    {
        public InvalidInputException(string Message) : base(Message) { }
    }
}
