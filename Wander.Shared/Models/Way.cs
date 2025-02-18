using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("Trails")]

    /*****************************
     *pulls map data from data base
     *and stores the segment id in 
     *int _id and ways as string
     *(typically a geojson)
     ****************************/
    public class Way
    {
        [Key]

        [Column("TrailID")]
        public int _id { get; set; }
        [Column("way")]
        public string _line { get; set; }

        [Column("TrailName")]
        public string _name { get; set; }
    }
}
