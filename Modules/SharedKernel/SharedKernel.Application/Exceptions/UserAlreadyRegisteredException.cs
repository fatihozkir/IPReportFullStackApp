namespace SharedKernel.Application.Exceptions
{
    /// <summary>
    /// The exception which is thrown when the provided email address is already registered
    /// </summary>
    public sealed class UserAlreadyRegisteredException : ConflictException
    {
        public UserAlreadyRegisteredException(string email) : base($"Another user has already been registered with this email address: {email}")
        {
        }
    }
}
