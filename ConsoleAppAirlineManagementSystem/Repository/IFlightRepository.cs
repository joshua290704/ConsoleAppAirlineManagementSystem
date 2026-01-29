using ConsoleAppAirlineManagementSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAirlineManagementSystem.Repository
{
    public interface IFlightRepository
    {
        List<FlightDetailsModel> GetAllFlights();
        FlightDetailsModel GetFlightById(int airlineFlightId);

        bool AddFlight(int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                       int arrAirportId, DateTime arrDate, TimeSpan arrTime);

        bool UpdateFlight(int airlineFlightId, int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                          int arrAirportId, DateTime arrDate, TimeSpan arrTime);

        bool DeleteFlight(int airlineFlightId);
    }
}