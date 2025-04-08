using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wander.Client.Classes
{
    // Holds the value of the current map edges
    public class Bounds
    {
        public LatLng? SouthWest { get; set; }
        public LatLng? NorthEast { get; set; }
    }

    // Latitude and Longitude pair
    public class LatLng
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}