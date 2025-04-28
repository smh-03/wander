using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Shared.Models
{
    public class SessionToken
    {
        [Table("sessiontokens")]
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
            public int UserID { get; set; }

            [Required]
            public string SessionToken { get; set; }
        }
    }
}
