namespace SharedKernel.Application.Exceptions
{
    public sealed class UserAlreadyRegisteredException : ConflictException
    {
        public UserAlreadyRegisteredException(string email) : base($"Another user has already been registered with this email address: {email}")
        {
        }
    }
}
