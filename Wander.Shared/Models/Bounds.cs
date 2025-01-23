using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Shared.Models
{
    public class Bounds
    {
        public LatLng SouthWest { get; set; }
        public LatLng NorthEast { get; set; }
    }

    public class LatLng
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}
