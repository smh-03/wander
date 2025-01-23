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
     *int Id and ways as string
     *point
     ****************************/
    public class Waypoint
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("point_id")]
        public int _Id { get; set; }
        [Column("point_way")]
        public string _point { get; set; }
    }
}