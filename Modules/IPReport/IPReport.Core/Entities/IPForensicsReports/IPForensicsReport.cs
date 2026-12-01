using SharedKernel.Core.Base;
using SharedKernel.Core.Base.Abilities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IPReport.Core.Entities.IPForensicsReports
{
    /// <summary>
    /// Database entity for IPR$IPForensicsReports table entries
    /// </summary>
    [Table("IPR$IPForensicsReports")]
    public partial class IPForensicsReport : EntityBase<long>, IHasCreationDate
    {
        /// <summary>
        /// Stores the foreign key of the issued AppUser
        /// </summary>
        public long AppUser_FK { get; set; }

        /// <summary>
        /// Stores the Creation Date of the report. By default <b>DateTime.UtcNow</b>
        /// </summary>
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Stores the encrypted report result
        /// </summary>
        [Required]
        public string EncryptedReport { get; set; }

        /// <summary>
        /// Stores the encryption associated data key
        /// </summary>
        [Required]
        public Guid EncryptionContextId { get; set; }


    }
}
