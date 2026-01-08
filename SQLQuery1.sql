-- 1. Create the New Clean Database
CREATE DATABASE ParkNRent_Final;
GO

USE ParkNRent_Final;
GO

-- 2. Create Users Table (Single Table Inheritance)
-- Stores Customers, Admins, and Chauffeurs
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL, -- In a real app, we would hash this!
    Role NVARCHAR(20) NOT NULL,     -- 'Customer', 'Admin', 'Chauffeur'
    
    -- CUSTOMER SPECIFIC
    LicenseNumber NVARCHAR(50) NULL,
    WalletBalance DECIMAL(18, 2) DEFAULT 0,

    -- ADMIN SPECIFIC
    ShiftDetails NVARCHAR(50) NULL,

    -- CHAUFFEUR SPECIFIC
    LicenseCategory NVARCHAR(50) NULL,
    ExperienceYears INT NULL
);
GO

-- 3. Create Vehicles Table (Single Table Inheritance)
-- Stores Cars, Bikes, and Trucks
CREATE TABLE Vehicles (
    VehicleId INT PRIMARY KEY IDENTITY(1,1),
    PlateNumber NVARCHAR(20) NOT NULL UNIQUE,
    ModelName NVARCHAR(50) NOT NULL,
    VehicleType NVARCHAR(20) NOT NULL, -- 'Car', 'Bike', 'Truck'
    IsAvailable BIT DEFAULT 1,         -- 1 = Available, 0 = Rented/Occupied
    
    -- CAR SPECIFIC
    HasAC BIT NULL,
    NumberOfDoors INT NULL,

    -- BIKE SPECIFIC
    HasHelmet BIT NULL,

    -- TRUCK SPECIFIC
    LoadCapacity DECIMAL(18, 2) NULL,
    
    -- PRICING
    HourlyRate DECIMAL(18, 2) DEFAULT 0, -- Used for Parking Logic
    DailyRate DECIMAL(18, 2) DEFAULT 0   -- Used for Rental Logic
);
GO

-- 4. Rental Bookings (Links Users and Vehicles)
CREATE TABLE RentalBookings (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    CustomerId INT NOT NULL,
    VehicleId INT NOT NULL,
    RentalDate DATETIME NOT NULL,
    ReturnDate DATETIME NOT NULL,
    TotalCost DECIMAL(18, 2) NOT NULL,
    IsDriverRequested BIT DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active', -- 'Active', 'Completed'
    
    FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    FOREIGN KEY (VehicleId) REFERENCES Vehicles(VehicleId)
);
GO

-- 5. Parking Tickets (For the Parking side of the business)
CREATE TABLE ParkingTickets (
    TicketId INT PRIMARY KEY IDENTITY(1,1),
    LicensePlate NVARCHAR(50) NOT NULL, -- We use plate string here to allow non-registered cars to park
    EntryTime DATETIME NOT NULL,
    ExitTime DATETIME NULL,
    AmountPaid DECIMAL(18, 2) DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active' -- 'Active' (Parked), 'Paid' (Left)
);
GO

-- 6. Transactions (The Money Trail)
CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    TransactionDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(18, 2) NOT NULL,
    TransactionType NVARCHAR(50) NOT NULL, -- "Rental Payment" or "Parking Fee"
    ReferenceId INT NOT NULL -- Stores the BookingId or TicketId so we can trace it back
);
GO

-- 1. Create the Table
CREATE TABLE ParkingSlots (
    SlotId INT PRIMARY KEY IDENTITY(1,1),
    SlotNumber NVARCHAR(10) NOT NULL UNIQUE, -- e.g., "A-1"
    IsOccupied BIT DEFAULT 0,                -- 0 = Empty, 1 = Full
    SlotType NVARCHAR(20) DEFAULT 'Car'      -- 'Car', 'Bike', 'Truck'
);
GO

-- 7. SEED DATA (Default Admin)
INSERT INTO Users (Username, Password, Role, ShiftDetails)
VALUES ('admin', 'admin123', 'Admin', 'Morning Shift');
GO

-- 8. SEED DATA (Default Vehicle for testing)
INSERT INTO Vehicles (PlateNumber, ModelName, VehicleType, HourlyRate, DailyRate, IsAvailable)
VALUES ('ABC-123', 'Toyota Corolla', 'Car', 10.00, 50.00, 1);
GO


-- 2. Seed some default slots
INSERT INTO ParkingSlots (SlotNumber, SlotType) VALUES 
('A-1', 'Car'), ('A-2', 'Car'), ('A-3', 'Car'),
('B-1', 'Bike'), ('B-2', 'Bike'),
('T-1', 'Truck');
GO

INSERT INTO ParkingSlots (SlotNumber, SlotType) VALUES 
('A-4', 'Car'), ('A-5', 'Car'), ('A-6', 'Car'),
('B-3', 'Bike'), ('B-4', 'Bike'),('B-5', 'Bike'),
('T-2', 'Truck'), ('T-3', 'Truck'),('T-4', 'Truck');
GO


INSERT INTO ParkingSlots (SlotNumber, SlotType) VALUES 
('A-7', 'Car'), ('A-8', 'Car'), ('A-9', 'Car'),
('B-6', 'Bike'), ('B-7', 'Bike'),('B-8', 'Bike'),
('T-5', 'Truck'), ('T-6', 'Truck'),('T-7', 'Truck');
GO

SELECT * FROM ParkingSlots;
