using System.ComponentModel.DataAnnotations;

namespace Auth.Application.Shared.DTOs.AppUsers.Inputs
{
    public sealed partial record InputRegisterUserDto
    {
        [Required]
        [MaxLength(100)]
        [MinLength(2)]
        public string FirstName { get; init; }

        [Required]
        [MaxLength(100)]
        [MinLength(2)]
        public string LastName { get; init; }

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; init; }

        [Required]
        [MaxLength(500)]
        [MinLength(6)]
        public string Password { get; init; }
    }
}
