using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wander.Shared.Models
{
    [Table("planet_osm_line")]
    public class Way
    {
        [Key]
        [Column("osm_id")]
        public int Id { get; set; }
        [Column("way")]
        public string Line { get; set; }
    }
}
