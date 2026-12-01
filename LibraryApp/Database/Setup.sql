IF DB_ID(N'LibraryDB') IS NULL CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO
IF OBJECT_ID(N'dbo.Authors',N'U') IS NULL CREATE TABLE dbo.Authors(Id INT IDENTITY PRIMARY KEY,FullName NVARCHAR(150) NOT NULL);
IF OBJECT_ID(N'dbo.Books',N'U') IS NULL CREATE TABLE dbo.Books(Id INT IDENTITY PRIMARY KEY,AuthorId INT NOT NULL REFERENCES dbo.Authors(Id),Title NVARCHAR(200) NOT NULL);
IF OBJECT_ID(N'dbo.Members',N'U') IS NULL CREATE TABLE dbo.Members(Id INT IDENTITY PRIMARY KEY,FullName NVARCHAR(150) NOT NULL,Email NVARCHAR(254) NOT NULL UNIQUE);
IF OBJECT_ID(N'dbo.Loans',N'U') IS NULL CREATE TABLE dbo.Loans(Id INT IDENTITY PRIMARY KEY,BookId INT NOT NULL REFERENCES dbo.Books(Id),MemberId INT NOT NULL REFERENCES dbo.Members(Id),LoanDate DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),ReturnDate DATETIME2(0) NULL,CONSTRAINT CK_Loans_Dates CHECK(ReturnDate IS NULL OR ReturnDate>=LoanDate));
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Loans') AND name=N'UX_Loans_ActiveBook') CREATE UNIQUE INDEX UX_Loans_ActiveBook ON dbo.Loans(BookId) WHERE ReturnDate IS NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Loans') AND name=N'IX_Loans_ActiveMember') CREATE INDEX IX_Loans_ActiveMember ON dbo.Loans(MemberId) WHERE ReturnDate IS NULL;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Authors) INSERT dbo.Authors(FullName) VALUES(N'Corc Oruell'),(N'Cəlil Məmmədquluzadə'),(N'Antuan de Sent-Ekzüperi'),(N'Fyodor Dostoyevski');
IF NOT EXISTS(SELECT 1 FROM dbo.Books)
BEGIN
 INSERT dbo.Books(AuthorId,Title) SELECT Id,N'1984' FROM dbo.Authors WHERE FullName=N'Corc Oruell';
 INSERT dbo.Books(AuthorId,Title) SELECT Id,N'Heyvanıstan' FROM dbo.Authors WHERE FullName=N'Corc Oruell';
 INSERT dbo.Books(AuthorId,Title) SELECT Id,N'Ölülər' FROM dbo.Authors WHERE FullName=N'Cəlil Məmmədquluzadə';
 INSERT dbo.Books(AuthorId,Title) SELECT Id,N'Balaca şahzadə' FROM dbo.Authors WHERE FullName=N'Antuan de Sent-Ekzüperi';
 INSERT dbo.Books(AuthorId,Title) SELECT Id,N'Cinayət və cəza' FROM dbo.Authors WHERE FullName=N'Fyodor Dostoyevski';
END;
IF NOT EXISTS(SELECT 1 FROM dbo.Members) INSERT dbo.Members(FullName,Email) VALUES(N'Aysel Məmmədova',N'aysel@example.com'),(N'Murad Əliyev',N'murad@example.com'),(N'Nigar Həsənova',N'nigar@example.com');
GO
