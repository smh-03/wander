using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("users")]
    /**************************
     * pulls from Users table
     * stores id as int _id and 
     * username as string name
     * password as string password
     * passwordsalt as string salt
     *************************/
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string Salt { get; set; } = null!;

        // Navigation properties
        public ICollection<UserTrail> UserTrails { get; set; } = new List<UserTrail>();
        public ICollection<UserPoint> Points { get; set; } = new List<UserPoint>();
    }
}