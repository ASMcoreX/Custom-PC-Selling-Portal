CREATE DATABASE CustomPCPortalDB;
GO

USE CustomPCPortalDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(15),
    Role VARCHAR(10) NOT NULL CHECK (Role IN ('Seller', 'Buyer')),
    Password VARCHAR(100) NOT NULL
);

CREATE TABLE PC_Build (
    BuildID INT IDENTITY(1,1) PRIMARY KEY,
    SellerID INT NOT NULL,
    BuildName VARCHAR(100) NOT NULL,
    CPU VARCHAR(100) NOT NULL,
    GPU VARCHAR(100) NOT NULL,
    RAM VARCHAR(50) NOT NULL,
    Storage VARCHAR(50) NOT NULL,
    Purpose VARCHAR(50) NOT NULL CHECK (Purpose IN ('Gaming', 'Office Work')),
    Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE Transaction_Log (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    BuyerID INT NOT NULL,
    BuildID INT NOT NULL,
    PurchaseMode VARCHAR(50) NOT NULL CHECK (PurchaseMode IN ('Online', 'Offline')),
    TotalAmount DECIMAL(10,2) NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE()
);
GO
