using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Shared.Models
{
    public class Trail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int _TrailID { get; set; }

        public string? _TrailName { get; set; }
        public double _TrailLength { get; set; }

        public ICollection<UserTrail> UserTrails { get; set; } = new List<UserTrail>();
        public ICollection<TrailSegment> Segments { get; set; } = new List<TrailSegment>();
    }
}
