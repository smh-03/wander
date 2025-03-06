using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetTopologySuite.Geometries;

namespace Wander.Shared.Models
{
    public class Trail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrailID { get; set; }

        public string? TrailName { get; set; }
        public double TrailLength { get; set; }
        public string? TrailHead { get; set; }

        [NotMapped]
        public ICollection<UserTrail> UserTrails { get; set; } = new List<UserTrail>();

        [NotMapped]
        public ICollection<TrailSegment> Segments { get; set; } = new List<TrailSegment>();
    }
}
