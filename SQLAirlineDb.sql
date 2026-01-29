Create database AirlineDb;
use AirLineDb;


--create Admin table

CREATE TABLE Admin (
    AdminId INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(255) NOT NULL
);


--create country table

CREATE TABLE Country (
    CountryId INT PRIMARY KEY IDENTITY(1,1),
    CountryName VARCHAR(100) NOT NULL UNIQUE
);

--City talbe

CREATE TABLE City (
    CityId INT PRIMARY KEY IDENTITY(1,1),
    CityName VARCHAR(100) NOT NULL,
    CountryId INT NOT NULL,
    FOREIGN KEY (CountryId) REFERENCES Country(CountryId)
);


-- airport table

CREATE TABLE Airport (
    AirportId INT PRIMARY KEY IDENTITY(1,1),
    AirportName VARCHAR(150) NOT NULL,
    CityId INT NOT NULL,
    CountryId INT NOT NULL,
    FOREIGN KEY (CityId) REFERENCES City(CityId),
    FOREIGN KEY (CountryId) REFERENCES Country(CountryId)
);


--tabl flight

CREATE TABLE Flight (
    FlightId INT PRIMARY KEY IDENTITY(1,1),
    FlightNumber VARCHAR(20) NOT NULL UNIQUE
);


--AirlineFlight

CREATE TABLE AirlineFlightDetails (
    AirlineFlightId INT PRIMARY KEY IDENTITY(1,1),

    FlightId INT NOT NULL,
    DepartureAirportId INT NOT NULL,
    DepartureDate DATE NOT NULL,
    DepartureTime TIME NOT NULL,

    ArrivalAirportId INT NOT NULL,
    ArrivalDate DATE NOT NULL,
    ArrivalTime TIME NOT NULL,

    FOREIGN KEY (FlightId) REFERENCES Flight(FlightId),
    FOREIGN KEY (DepartureAirportId) REFERENCES Airport(AirportId),
    FOREIGN KEY (ArrivalAirportId) REFERENCES Airport(AirportId)
);




-- stored procedures

--add flight details

Create procedure sp_AddFlightDetails
(
		@FlightId Int,
		@DepartureAirportId Int,
		@DepartureDate Date,
		@DepartureTime Time,
		@ArrivalAirportId Int,
		@ArrivalDate Date,
		@ArrivalTime Time
		)
		AS
		BEGIN
			Insert Into AirlineFlightDetails
			(FlightId,DepartureAirportId,DepartureDate,DepartureTime,ArrivalAirportId,ArrivalDate,ArrivalTime)
			Values
			(@FlightId,@DepartureAirportId,@DepartureDate,@DepartureTime,@ArrivalAirportId,@ArrivalDate,@ArrivalTime)
End


--Displaying all flight details

Create Procedure sp_GetAllFlightDetails
As
Begin
	 SELECT 
        afd.AirlineFlightId,
        f.FlightNumber,
        da.AirportName AS DepartureAirport,
        afd.DepartureDate,
        afd.DepartureTime,
        aa.AirportName AS ArrivalAirport,
        afd.ArrivalDate,
        afd.ArrivalTime
    FROM AirlineFlightDetails afd
    JOIN Flight f ON afd.FlightId = f.FlightId
    JOIN Airport da ON afd.DepartureAirportId = da.AirportId
    JOIN Airport aa ON afd.ArrivalAirportId = aa.AirportId
END



--Search Flight By Id

Create Procedure sp_GetFlightById
(
    @AirlineFlightId Int
)
As
Begin
    Select 
        afd.AirlineFlightId,
        f.FlightNumber,
        da.AirportName AS DepartureAirport,
        afd.DepartureDate,
        afd.DepartureTime,
        aa.AirportName AS ArrivalAirport,
        afd.ArrivalDate,
        afd.ArrivalTime
    From AirlineFlightDetails afd
    Join Flight f ON afd.FlightId=f.FlightId
    Join Airport da ON afd.DepartureAirportId=da.AirportId
    Join Airport aa ON afd.ArrivalAirportId=aa.AirportId
    Where afd.AirlineFlightId=@AirlineFlightId
End

-- Update the flight dEtails


Create Procedure sp_UpdateFlightDetails
(
    @AirlineFlightId Int,
    @FlightId Int,
    @DepartureAirportId Int,
    @DepartureDate Date,
    @DepartureTime Time,
    @ArrivalAirportId Int,
    @ArrivalDate Date,
    @ArrivalTime Time
)
As
Begin
    Update AirlineFlightDetails
    Set
        FlightId=@FlightId,
        DepartureAirportId=@DepartureAirportId,
        DepartureDate=@DepartureDate,
        DepartureTime=@DepartureTime,
        ArrivalAirportId=@ArrivalAirportId,
        ArrivalDate=@ArrivalDate,
        ArrivalTime=@ArrivalTime
    Where AirlineFlightId=@AirlineFlightId
End


--Delete Flight Details



Create Procedure sp_DeleteFlightDetails
(
    @AirlineFlightId Int
)
As
Begin
    Delete from AirlineFlightDetails
    Where AirlineFlightId = @AirlineFlightId
End



--Login Procedure

Create Procedure sp_AdminLogin
(
    @Username VARCHAR(50),
    @Password VARCHAR(255)
)
AS
BEGIN
    SELECT AdminId, Username
    FROM Admin
    WHERE Username = @Username AND Password = @Password
END


--checking the login


INSERT INTO Admin (Username, Password)
VALUES ('admin', 'admin123');


EXEC sp_AdminLogin 
    @Username = 'admin',
    @Password = 'admin123';


	SELECT * FROM Airport;
SELECT * FROM Flight;


INSERT INTO Country VALUES ('India');      -- CountryId = 1
INSERT INTO Country VALUES ('Dubai');        -- CountryId = 2


INSERT INTO City VALUES ('Chennai',1);     -- CityId = 1
INSERT INTO City VALUES ('Delhi',1);       -- CityId = 2
INSERT INTO City VALUES ('Mumbai',1);      -- CityId = 3
INSERT INTO City VALUES ('New York',2);    -- CityId = 4
INSERT INTO City VALUES ('Los Angeles',2); -- CityId = 5

INSERT INTO Airport VALUES ('Chennai International Airport',1,1); -- AirportId = 1
INSERT INTO Airport VALUES ('Delhi International Airport',2,1);   -- AirportId = 2
INSERT INTO Airport VALUES ('Mumbai International Airport',3,1);  -- AirportId = 3
INSERT INTO Airport VALUES ('JFK International Airport',4,2);     -- AirportId = 4
INSERT INTO Airport VALUES ('LAX International Airport',5,2);     -- AirportId = 5



INSERT INTO Flight VALUES ('FW101'); -- FlightId = 1
INSERT INTO Flight VALUES ('FW102'); -- FlightId = 2
INSERT INTO Flight VALUES ('FW103'); -- FlightId = 3
INSERT INTO Flight VALUES ('FW104'); -- FlightId = 4
INSERT INTO Flight VALUES ('FW105'); -- FlightId = 5

INSERT INTO AirlineFlightDetails VALUES
(1, 1, '2026-03-01', '09:00', 2, '2026-03-01', '11:00'),
(2, 2, '2026-03-02', '10:00', 3, '2026-03-02', '12:00'),
(3, 3, '2026-03-03', '08:30', 4, '2026-03-03', '20:00'),
(4, 4, '2026-03-04', '22:00', 5, '2026-03-05', '06:00'),
(5, 5, '2026-03-06', '14:00', 1, '2026-03-06', '22:00');


SELECT * FROM Country;
SELECT * FROM City;
SELECT * FROM Airport;
SELECT * FROM Flight;
SELECT * FROM AirlineFlightDetails;
