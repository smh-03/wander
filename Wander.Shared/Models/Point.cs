using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Shared.Models
{
    [Table("planet_osm_point")]
    /*****************************
     *pulls map data from data base
     *and stores the segment id in 
     *int Id and ways as string
     *point
     ****************************/
    public class point
    {
        [Key]
        [Column("osm_id")]
        public int _Id { get; set; }
        [Column("way")]
        public string _point { get; set; }
    }
}
