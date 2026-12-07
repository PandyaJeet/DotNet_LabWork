-- Run once on (localdb)\MSSQLLocalDB (SSMS: New Query, paste, Execute)
IF DB_ID('ALLINONE') IS NULL
    CREATE DATABASE ALLINONE;
GO

USE ALLINONE;
GO

-- Task 34 : Id, Name, City, Mobile
IF OBJECT_ID('Person') IS NULL
BEGIN
    CREATE TABLE Person
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(50),
        City VARCHAR(50),
        Mobile VARCHAR(15)
    );
    INSERT INTO Person (Name, City, Mobile) VALUES
    ('kamini', 'abcd', '8768757656'),
    ('Nilay', 'Anand', '9428900767'),
    ('Hiren', 'Baroda', '9978824138');
END
GO

-- Task 35 : Student Management System
IF OBJECT_ID('Student') IS NULL
BEGIN
    CREATE TABLE Student
    (
        StudentID INT PRIMARY KEY,
        Name VARCHAR(50),
        Course VARCHAR(50),
        Semester INT,
        Mobile VARCHAR(15)
    );
    INSERT INTO Student (StudentID, Name, Course, Semester, Mobile) VALUES
    (1, 'Kamini', 'ABCD', 4, '8768757656'),
    (2, 'Riya', 'BCA', 3, '9428900767'),
    (3, 'Rahul', 'BSC', 2, '9823456780');
END
GO

-- Task 36 : Library Book Management System
IF OBJECT_ID('Book') IS NULL
BEGIN
    CREATE TABLE Book
    (
        BookID INT PRIMARY KEY,
        BookName VARCHAR(50),
        Author VARCHAR(50),
        Category VARCHAR(50),
        Price DECIMAL(10,2)
    );
    INSERT INTO Book (BookID, BookName, Author, Category, Price) VALUES
    (101, 'C# Basics', 'John Smith', 'Programming', 450),
    (102, 'Python', 'David', 'Programming', 550),
    (103, 'SQL Server', 'Mark', 'Database', 600);
END
GO
