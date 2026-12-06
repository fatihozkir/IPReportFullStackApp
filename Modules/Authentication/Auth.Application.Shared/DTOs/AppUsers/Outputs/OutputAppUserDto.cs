namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    /// <summary>
    /// Output data transfer object which contains the AppUser information allowed to be returned from the application layer.
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="FirstName"></param>
    /// <param name="LastName"></param>
    /// <param name="Email"></param>
    public sealed partial record OutputAppUserDto(long Id, string FirstName, string LastName, string Email);
}
