using System.ComponentModel.DataAnnotations;

namespace Auth.Application.Shared.DTOs.AppUsers.Inputs
{
    public record InputLoginUserDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

}
