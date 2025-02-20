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
        public int _UserID { get; set; }

        [Required]
        public string _Username { get; set; } = null!;

        [Required]
        public string _Email { get; set; } = null!;

        [Required]
        public string _Password { get; set; } = null!;

        [Required]
        public string _Salt { get; set; } = null!;

        // Navigation properties
        public ICollection<UserTrail> UserTrails { get; set; } = new List<UserTrail>();
        public ICollection<UserPoint> Points { get; set; } = new List<UserPoint>();
    }
}