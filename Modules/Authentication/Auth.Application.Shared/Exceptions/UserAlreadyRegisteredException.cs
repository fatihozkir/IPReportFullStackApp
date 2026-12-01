namespace Auth.Application.Shared.Exceptions
{
    public class UserAlreadyRegisteredException:Exception
    {
        public UserAlreadyRegisteredException(string email):base($"Another user has already been saved with this email address: {email}")
        {

        }
    }
}
