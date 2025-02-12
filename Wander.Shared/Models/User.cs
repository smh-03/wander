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
        [Column("userid")]
        public int _id { get; set; }
        [Column("username")]
        public string _name { get; set; }
        [Column("userpassword")]
        public string _password { get; set; }
        [Column("userpasswordsalt")]
        public string _salt { get; set; }
    }
}
