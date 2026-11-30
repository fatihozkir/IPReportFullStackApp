using System.ComponentModel.DataAnnotations;

namespace Auth.Application.Shared.DTOs.AppUsers.Inputs
{
    public partial record SaveAppUserDto
    {
        [Required]
        [MaxLength(100)]
        public required string FirstName { get; init; }

        [Required]
        [MaxLength(100)]
        public required string LastName { get; init; }

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public required string Email { get; init; }

        [Required]
        [MaxLength(500)]
        public required string Password { get; init; }
    }
}
