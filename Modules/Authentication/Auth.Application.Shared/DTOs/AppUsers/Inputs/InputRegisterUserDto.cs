using System.ComponentModel.DataAnnotations;

namespace Auth.Application.Shared.DTOs.AppUsers.Inputs
{
    /// <summary>
    /// Input data transfer object which involves required registration fields to create an AppUser.
    /// </summary>
    public sealed partial record InputRegisterUserDto
    {
        /// <summary>
        /// Gets and sets the FirstName value.
        /// Required, MaxLength(100),MinLength(2)
        /// </summary>
        [Required]
        [MaxLength(100)]
        [MinLength(2)]
        public string FirstName { get; init; }

        /// <summary>
        /// Gets and sets the LastName value.
        /// Required, MaxLength(100),MinLength(2)
        /// </summary>
        [Required]
        [MaxLength(100)]
        [MinLength(2)]
        public string LastName { get; init; }

        /// <summary>
        /// Gets and sets the Email value.
        /// Required, MaxLength(254)
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; init; }

        /// <summary>
        /// Gets and sets the Password value.
        /// Required, MaxLength(500),MinLength(6)
        /// </summary>
        [Required]
        [MaxLength(500)]
        [MinLength(6)]
        public string Password { get; init; }
    }
}
