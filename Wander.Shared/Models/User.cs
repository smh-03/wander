using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [Column("userid")]
        public int Id { get; set; }
        [Column("username")]
        public string Name { get; set; }
    }
}
