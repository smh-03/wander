using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("TrailSegments")]
    /*****************************
     *pulls map data from data base
     *and stores the segment id in 
     *int _id and ways as string
     *(typically a geojson)
     ****************************/
    public class TrailSegment
    {
        [Key]
        [Column(Order = 1)]
        public int _TrailID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int _SegmentID { get; set; }

        public string? _Terrain { get; set; }

        public double _Distance { get; set; }

        public Geometry? _SegmentPath { get; set; }

        //IYKYK
        public Trail? _Trail { get; set; }
    }
}