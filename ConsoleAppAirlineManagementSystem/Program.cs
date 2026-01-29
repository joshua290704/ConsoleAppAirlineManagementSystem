using ConsoleAppAirlineManagementSystem.Model;
using ConsoleAppAirlineManagementSystem.Repository;
using System;
using System.Collections.Generic;

namespace ConsoleAppAirlineManagementSystem
{
    public class Program
    {
        static void Main()
        {
            var adminRepo = new AdminRepository();

            Console.WriteLine("Admin Login");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            AdminModel admin = adminRepo.Login(username, password);

            if (admin == null)
            {
                Console.WriteLine("Invalid Username or Password");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nLogin Successful! Welcome " + admin.Username);

            var flightRepo = new FlightRepository();

            while (true)
            {
                Console.WriteLine("\n===== Admin Menu =====");
                Console.WriteLine("1. List All Flights");
                Console.WriteLine("2. Search Flight By Id");
                Console.WriteLine("3. Add Flight");
                Console.WriteLine("4. Update Flight");
                Console.WriteLine("5. Delete Flight");
                Console.WriteLine("0. Exit");
                Console.Write("Select Option: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        ListFlights(flightRepo);
                        break;

                    case 2:
                        SearchFlight(flightRepo);
                        break;

                    case 3:
                        AddFlight(flightRepo);
                        break;

                    case 4:
                        UpdateFlight(flightRepo);
                        break;

                    case 5:
                        DeleteFlight(flightRepo);
                        break;

                    case 0:
                        Console.WriteLine("Thank You!");
                        Console.ReadKey();
                        return;
                }
            }
        }

        #region Input validation

        static int ReadInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid input! Enter a number: ");
            }
            return value;
        }

        static DateTime ReadDate()
        {
            DateTime date;
            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.Write("Invalid date! Enter again (yyyy-mm-dd): ");
            }
            return date;
        }

        static TimeSpan ReadTime()
        {
            TimeSpan time;
            while (!TimeSpan.TryParse(Console.ReadLine(), out time))
            {
                Console.Write("Invalid time! Enter again (HH:mm): ");
            }
            return time;
        }

        #endregion

        #region List Flights

        static void ListFlights(FlightRepository repo)
        {
            var flights = repo.GetAllFlights();

            if (flights == null || flights.Count == 0)
            {
                Console.WriteLine("\nNo Flight Data Available.");
                return;
            }

            Console.WriteLine("\n--- Flight List ---");
            foreach (var f in flights)
            {
                Console.WriteLine($"{f.AirlineFlightId} | {f.FlightNumber} | {f.DepartureAirport} -> {f.ArrivalAirport} | {f.DepartureDate:dd-MM-yyyy} {f.DepartureTime}");
            }
        }
        #endregion
        #region Search flights
        static void SearchFlight(FlightRepository repo)
        {
            Console.Write("Enter AirlineFlightId: ");
            int id = ReadInt();

            var flight = repo.GetFlightById(id);
            if (flight != null)
                Console.WriteLine($"{flight.FlightNumber} | {flight.DepartureAirport} -> {flight.ArrivalAirport}");
            else
                Console.WriteLine("Flight Not Found");
        }
        #endregion
        #region Add flights
        static void AddFlight(FlightRepository repo)
        {
            Console.Write("FlightId: ");
            int fid = ReadInt();

            Console.Write("DepartureAirportId: ");
            int depA = ReadInt();

            Console.Write("DepartureDate (yyyy-mm-dd): ");
            DateTime depD = ReadDate();

            Console.Write("DepartureTime (HH:mm): ");
            TimeSpan depT = ReadTime();

            Console.Write("ArrivalAirportId: ");
            int arrA = ReadInt();

            Console.Write("ArrivalDate (yyyy-mm-dd): ");
            DateTime arrD = ReadDate();

            Console.Write("ArrivalTime (HH:mm): ");
            TimeSpan arrT = ReadTime();

            bool result = repo.AddFlight(fid, depA, depD, depT, arrA, arrD, arrT);

            if (result)
                Console.WriteLine("Flight Added Successfully!");
            else
                Console.WriteLine("Flight Add Failed!");

        }
        #endregion
        #region Update flights
        static void UpdateFlight(FlightRepository repo)
        {
            Console.Write("AirlineFlightId to Update: ");
            int uid = ReadInt();

            Console.Write("New FlightId: ");
            int nfid = ReadInt();

            Console.Write("New DepartureAirportId: ");
            int ndepA = ReadInt();

            Console.Write("New DepartureDate: ");
            DateTime ndepD = ReadDate();

            Console.Write("New DepartureTime: ");
            TimeSpan ndepT = ReadTime();

            Console.Write("New ArrivalAirportId: ");
            int narrA = ReadInt();

            Console.Write("New ArrivalDate: ");
            DateTime narrD = ReadDate();

            Console.Write("New ArrivalTime: ");
            TimeSpan narrT = ReadTime();

            repo.UpdateFlight(uid, nfid, ndepA, ndepD, ndepT, narrA, narrD, narrT);
            Console.WriteLine("Flight Updated Successfully!");
        }
        #endregion
        #region Delete flights
        static void DeleteFlight(FlightRepository repo)
        {
            Console.Write("AirlineFlightId to Delete: ");
            int did = ReadInt();

            repo.DeleteFlight(did);
            Console.WriteLine("Flight Deleted Successfully!");
        }

        #endregion
    }
}
