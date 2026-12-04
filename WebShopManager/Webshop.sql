-- WebShopManager adatbazis
-- MySQL / MariaDB
-- Futtatas: MySQL Workbench vagy phpMyAdmin SQL feluleten

CREATE DATABASE IF NOT EXISTS webshopdb
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;

USE webshopdb;

CREATE TABLE IF NOT EXISTS Categories (
    CategoryId INT NOT NULL AUTO_INCREMENT,
    CategoryName VARCHAR(100) NOT NULL,
    PRIMARY KEY (CategoryId),
    UNIQUE KEY UQ_Categories_CategoryName (CategoryName)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Products (
    ProductId INT NOT NULL AUTO_INCREMENT,
    ProductCode VARCHAR(20) NOT NULL,
    ProductName VARCHAR(150) NOT NULL,
    CategoryId INT NOT NULL,
    Unit VARCHAR(30) NOT NULL,
    ListPrice DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (ProductId),
    UNIQUE KEY UQ_Products_ProductCode (ProductCode),
    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Customers (
    CustomerId INT NOT NULL AUTO_INCREMENT,
    Email VARCHAR(150) NOT NULL,
    CustomerName VARCHAR(120) NOT NULL,
    City VARCHAR(100) NOT NULL,
    PRIMARY KEY (CustomerId),
    UNIQUE KEY UQ_Customers_Email (Email)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS Orders (
    OrderId INT NOT NULL AUTO_INCREMENT,
    OrderNumber VARCHAR(30) NOT NULL,
    OrderDate DATE NOT NULL,
    CustomerId INT NOT NULL,
    Status VARCHAR(40) NOT NULL,
    PRIMARY KEY (OrderId),
    UNIQUE KEY UQ_Orders_OrderNumber (OrderNumber),
    CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS OrderItems (
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (OrderId, ProductId),
    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK_OrderItems_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
) ENGINE=InnoDB;
