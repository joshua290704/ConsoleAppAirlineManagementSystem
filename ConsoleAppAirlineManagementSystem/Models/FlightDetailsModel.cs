using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAirlineManagementSystem.Model
{
    public class FlightDetailsModel
    {
        public int AirlineFlightId { get; set; }
        public string FlightNumber { get; set; }

        public string DepartureAirport { get; set; }
        public DateTime DepartureDate { get; set; }
        public TimeSpan DepartureTime { get; set; }

        public string ArrivalAirport { get; set; }
        public DateTime ArrivalDate { get; set; }
        public TimeSpan ArrivalTime { get; set; }
    }
}