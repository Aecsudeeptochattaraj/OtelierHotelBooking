using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelierFunctionHotelBooking.Models
{
    [Table("userroles")] // Table name must match DB
    public class userroles
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("userid")]
        public string UserId { get; set; } = null!; // Email or sub from JWT

        [Required]
        [MaxLength(50)]
        [Column("role")]
        public string Role { get; set; } = null!;   // 'staff', 'reception', etc.
    }
}
