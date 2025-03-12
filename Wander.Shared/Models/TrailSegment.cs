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
        public int TrailID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SegmentID { get; set; }

        public string? Terrain { get; set; }

        public double Distance { get; set; }

        public string? SegmentPath { get; set; }

        public List<double>? ElevationPath { get; set; }

        [NotMapped]
        public Trail? Trail { get; set; }
    }
}