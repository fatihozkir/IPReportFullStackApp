using System.ComponentModel.DataAnnotations;

namespace Auth.Application.Shared.DTOs.AppUsers.Inputs
{
    /// <summary>
    /// Input data transfer object which involves the required credentials to authenticate a user during login.
    /// </summary>
    public sealed partial record InputLoginUserDto
    {
        /// <summary>
        /// Provides the user inputted email information 
        /// Required field and must be in the correct email address format
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Provides the user inputted plain password information 
        /// Required field
        /// </summary>
        [Required]
        public string Password { get; set; }
    }

}
