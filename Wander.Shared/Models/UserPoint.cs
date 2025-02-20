using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetTopologySuite.Geometries;
using System.Runtime.InteropServices;

namespace Wander.Shared.Models
{
    [Table("temp_points")]
    /*****************************
     *pulls map data from data base
     *and stores the segment id in 
     *int _id and point as string
     ****************************/
    public class UserPoint
    {
        [Key]
        [Column(Order = 1)]
        public int _UserID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        public int _PointID { get; set; }

        public string _Waypoint { get; set; } = null!;
        public string? _PointName { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}