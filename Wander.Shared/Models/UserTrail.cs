using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Shared.Models
{
    public class UserTrail
    {
        [Key]
        [Column(Order = 1)]
        public int _UserID { get; set; }

        [Key]
        [Column(Order = 2)]
        public int _TrailID { get; set; }

        public User? _User { get; set; }
        public Trail? _Trail { get; set; }
    }
}
