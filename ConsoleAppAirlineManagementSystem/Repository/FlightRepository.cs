using ConsoleAppAirlineManagementSystem.DatabaseHelper;
using ConsoleAppAirlineManagementSystem.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAirlineManagementSystem.Repository
{
    public class FlightRepository : IFlightRepository
    {
        public List<FlightDetailsModel> GetAllFlights()
        {
            List<FlightDetailsModel> list = new List<FlightDetailsModel>();

            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllFlightDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new FlightDetailsModel
                    {
                        AirlineFlightId = (int)dr["AirlineFlightId"],
                        FlightNumber = dr["FlightNumber"].ToString(),
                        DepartureAirport = dr["DepartureAirport"].ToString(),
                        DepartureDate = (DateTime)dr["DepartureDate"],
                        DepartureTime = (TimeSpan)dr["DepartureTime"],
                        ArrivalAirport = dr["ArrivalAirport"].ToString(),
                        ArrivalDate = (DateTime)dr["ArrivalDate"],
                        ArrivalTime = (TimeSpan)dr["ArrivalTime"]
                    });
                }
            }
            return list;
        }

        public FlightDetailsModel GetFlightById(int airlineFlightId)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetFlightById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AirlineFlightId", airlineFlightId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new FlightDetailsModel
                    {
                        AirlineFlightId = (int)dr["AirlineFlightId"],
                        FlightNumber = dr["FlightNumber"].ToString(),
                        DepartureAirport = dr["DepartureAirport"].ToString(),
                        DepartureDate = (DateTime)dr["DepartureDate"],
                        DepartureTime = (TimeSpan)dr["DepartureTime"],
                        ArrivalAirport = dr["ArrivalAirport"].ToString(),
                        ArrivalDate = (DateTime)dr["ArrivalDate"],
                        ArrivalTime = (TimeSpan)dr["ArrivalTime"]
                    };
                }
            }
            return null;
        }

        public bool AddFlight(int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                      int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_AddFlightDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FlightId", flightId);
                    cmd.Parameters.AddWithValue("@DepartureAirportId", depAirportId);
                    cmd.Parameters.AddWithValue("@DepartureDate", depDate);
                    cmd.Parameters.AddWithValue("@DepartureTime", depTime);
                    cmd.Parameters.AddWithValue("@ArrivalAirportId", arrAirportId);
                    cmd.Parameters.AddWithValue("@ArrivalDate", arrDate);
                    cmd.Parameters.AddWithValue("@ArrivalTime", arrTime);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }


        public bool UpdateFlight(int airlineFlightId, int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                         int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdateFlightDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AirlineFlightId", airlineFlightId);
                    cmd.Parameters.AddWithValue("@FlightId", flightId);
                    cmd.Parameters.AddWithValue("@DepartureAirportId", depAirportId);
                    cmd.Parameters.AddWithValue("@DepartureDate", depDate);
                    cmd.Parameters.AddWithValue("@DepartureTime", depTime);
                    cmd.Parameters.AddWithValue("@ArrivalAirportId", arrAirportId);
                    cmd.Parameters.AddWithValue("@ArrivalDate", arrDate);
                    cmd.Parameters.AddWithValue("@ArrivalTime", arrTime);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }


        public bool DeleteFlight(int airlineFlightId)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteFlightDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AirlineFlightId", airlineFlightId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }

    }
}