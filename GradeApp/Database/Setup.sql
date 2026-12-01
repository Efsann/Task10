IF DB_ID(N'GradeDB') IS NULL CREATE DATABASE GradeDB;
GO
USE GradeDB;
GO
IF OBJECT_ID(N'dbo.Students',N'U') IS NULL CREATE TABLE dbo.Students(Id INT IDENTITY PRIMARY KEY,FullName NVARCHAR(100) NOT NULL);
IF OBJECT_ID(N'dbo.Courses',N'U') IS NULL CREATE TABLE dbo.Courses(Id INT IDENTITY PRIMARY KEY,Name NVARCHAR(100) NOT NULL UNIQUE);
IF OBJECT_ID(N'dbo.Grades',N'U') IS NULL CREATE TABLE dbo.Grades(Id INT IDENTITY PRIMARY KEY,StudentId INT NOT NULL REFERENCES dbo.Students(Id),CourseId INT NOT NULL REFERENCES dbo.Courses(Id),Score INT NOT NULL CHECK(Score BETWEEN 0 AND 100),CONSTRAINT UQ_Grades_StudentCourse UNIQUE(StudentId,CourseId));
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Students) INSERT dbo.Students(FullName) VALUES(N'Aysel Məmmədova'),(N'Murad Əliyev'),(N'Nigar Həsənova');
IF NOT EXISTS(SELECT 1 FROM dbo.Courses) INSERT dbo.Courses(Name) VALUES(N'C#'),(N'Verilənlər bazası'),(N'DevOps');
GO
