namespace SharedKernel.Application.Exceptions
{
    /// <summary>
    /// Base exception for an operation which conflicts with the current application state
    /// </summary>
    public abstract class ConflictException : Exception
    {
        protected ConflictException(string message) : base(message)
        {

        }
    }
}
