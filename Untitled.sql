CREATE DATABASE IF NOT EXISTS BudgetManagement;
USE BudgetManagement;

-- ==========================
-- Bảng Users
-- ==========================
CREATE TABLE Users (
    Id CHAR(36) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Phone VARCHAR(20),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
        ON UPDATE CURRENT_TIMESTAMP
);

-- ==========================
-- Bảng Categories
-- ==========================
CREATE TABLE Categories (
    Id CHAR(36) PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Type ENUM('Income','Expense') NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT FK_Categories_User
        FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE
);

-- ==========================
-- Bảng Transactions
-- ==========================
CREATE TABLE Transactions (
    Id CHAR(36) PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    CategoryId CHAR(36) NOT NULL,

    Type ENUM('Income','Expense') NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Description VARCHAR(255),

    TransactionDate DATE NOT NULL,

    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT FK_Transactions_User
        FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Transactions_Category
        FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id)
        ON DELETE CASCADE
);

-- ==========================
-- Bảng Budgets
-- ==========================
CREATE TABLE Budgets (
    Id CHAR(36) PRIMARY KEY,

    UserId CHAR(36) NOT NULL,

    CategoryId CHAR(36) NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    BudgetMonth INT NOT NULL,

    BudgetYear INT NOT NULL,

    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT FK_Budgets_User
        FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Budgets_Category
        FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id)
        ON DELETE CASCADE
);

-- ==========================
-- Bảng Notifications
-- ==========================
CREATE TABLE Notifications (
    Id CHAR(36) PRIMARY KEY,

    UserId CHAR(36) NOT NULL,

    Title VARCHAR(200) NOT NULL,

    Message TEXT,

    IsRead BOOLEAN DEFAULT FALSE,

    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT FK_Notifications_User
        FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE
);