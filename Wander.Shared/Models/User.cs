using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("users")]
    /**************************
     * pulls from Users table
     * stores id as int Id and 
     * name as string Name
     *************************/
    public class User
    {
        [Key]
        [Column("userid")]
        public int _id { get; set; }
        [Column("username")]
        public string _name { get; set; }
    }
}
