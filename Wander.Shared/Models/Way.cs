using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("planet_osm_line")]
    /*****************************
     *pulls map data from data base
     *and stores the segment id in 
     *int Id and ways as LineString
     *Line
     ****************************/
    public class Way
    {
        [Key]
        [Column("osm_id")]
        public int Id { get; set; }
        [Column("way")]
        public LineString Line { get; set; }
    }
}
