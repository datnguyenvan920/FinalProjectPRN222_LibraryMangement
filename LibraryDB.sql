CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

-- Table: Publishers
CREATE TABLE Publishers (
    PublisherID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Address NVARCHAR(255),
    Phone NVARCHAR(20),
    Email NVARCHAR(100)
);
GO

-- Table: Authors
CREATE TABLE Authors (
    AuthorID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Bio NVARCHAR(MAX),
    BirthDate DATE
);
GO

-- 4️⃣ Table: Categories
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255)
);
GO

-- Table: Books
CREATE TABLE Books (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    ISBN NVARCHAR(20) UNIQUE,
    PublisherID INT FOREIGN KEY REFERENCES Publishers(PublisherID),
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    PublishYear INT,
    Description NVARCHAR(MAX),
    TotalCopies INT NOT NULL DEFAULT 1,
    AvailableCopies INT NOT NULL DEFAULT 1
);
GO

-- Table: BookAuthors (Many-to-Many)
CREATE TABLE BookAuthors (
    BookID INT FOREIGN KEY REFERENCES Books(BookID) ON DELETE CASCADE,
    AuthorID INT FOREIGN KEY REFERENCES Authors(AuthorID) ON DELETE CASCADE,
    PRIMARY KEY (BookID, AuthorID)
);
GO

-- Table: Users (Library Members + Staff)
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    Role NVARCHAR(50) CHECK (Role IN ('Member', 'Staff', 'Admin')),
    Username NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
GO

-- Table: BorrowRecords
CREATE TABLE BorrowRecords (
    BorrowID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    BookID INT FOREIGN KEY REFERENCES Books(BookID),
    BorrowDate DATETIME DEFAULT GETDATE(),
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,
    Status NVARCHAR(50) CHECK (Status IN ('Borrowed', 'Returned', 'Overdue')) DEFAULT 'Borrowed',
    ProcessedBy INT FOREIGN KEY REFERENCES Users(UserID)
);
GO

-- Table: FineRecords (optional)
CREATE TABLE FineRecords (
    FineID INT IDENTITY(1,1) PRIMARY KEY,
    BorrowID INT FOREIGN KEY REFERENCES BorrowRecords(BorrowID),
    Amount DECIMAL(10,2) NOT NULL,
    IsPaid BIT DEFAULT 0,
    IssuedDate DATETIME DEFAULT GETDATE(),
    PaidDate DATETIME NULL
);
GO

-- Indexes for performance
CREATE INDEX IDX_Books_Title ON Books (Title);
CREATE INDEX IDX_Books_ISBN ON Books (ISBN);
CREATE INDEX IDX_Users_Email ON Users (Email);
CREATE INDEX IDX_BorrowRecords_UserID ON BorrowRecords (UserID);
CREATE INDEX IDX_BorrowRecords_Status ON BorrowRecords (Status);
GO

-- Sample Data Insertion
INSERT INTO Publishers (Name, Address, Phone, Email)
VALUES 
('Penguin Books', '375 Hudson Street, New York', '123-456-7890', 'contact@penguin.com'),
('HarperCollins', '195 Broadway, New York', '987-654-3210', 'info@harpercollins.com');
GO

INSERT INTO Categories (CategoryName, Description)
VALUES 
('Science Fiction', 'Books about futuristic science and technology'),
('History', 'Historical accounts and analysis'),
('Programming', 'Books about software development');
GO

INSERT INTO Authors (FullName, Bio, BirthDate)
VALUES 
('Isaac Asimov', 'Science fiction writer and professor of biochemistry', '1920-01-02'),
('Yuval Noah Harari', 'Historian and author of Sapiens', '1976-02-24'),
('Robert C. Martin', 'Software engineer and author of Clean Code', '1952-12-05');
GO

INSERT INTO Books (Title, ISBN, PublisherID, CategoryID, PublishYear, Description, TotalCopies, AvailableCopies)
VALUES 
('Foundation', '9781234567890', 1, 1, 1951, 'Classic sci-fi novel about the fall of the Galactic Empire', 5, 5),
('Sapiens: A Brief History of Humankind', '9780062316097', 2, 2, 2011, 'Exploration of human history', 3, 3),
('Clean Code', '9780132350884', 2, 3, 2008, 'Handbook of Agile Software Craftsmanship', 4, 4);
GO

INSERT INTO BookAuthors (BookID, AuthorID)
VALUES 
(1, 1),
(2, 2),
(3, 3);
GO

INSERT INTO Users (FullName, Email, Phone, Address, Role, Username, PasswordHash)
VALUES 
('Alice Smith', 'alice@example.com', '0909123456', '123 Main St', 'Member', 'alice', 'hash123'),
('Bob Johnson', 'bob@example.com', '0911222333', '456 Maple Rd', 'Staff', 'bob', 'hash456'),
('Charlie Brown', 'charlie@example.com', '0988777666', '789 Oak Ave', 'Admin', 'charlie', 'hash789');
GO

INSERT INTO BorrowRecords (UserID, BookID, DueDate, ProcessedBy)
VALUES 
(1, 1, DATEADD(DAY, 14, GETDATE()), 2),
(1, 3, DATEADD(DAY, 14, GETDATE()), 2);
GO