IF DB_ID(N'StudentTeacherManagement') IS NULL CREATE DATABASE StudentTeacherManagement;
GO
USE StudentTeacherManagement;
GO
IF OBJECT_ID(N'dbo.Records', N'U') IS NOT NULL DROP TABLE dbo.Records;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN ('Student','Teacher')),
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
CREATE TABLE dbo.Records (
    RecordId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Records PRIMARY KEY,
    Title NVARCHAR(160) NOT NULL,
    Description NVARCHAR(2000) NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Records_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2 NULL,
    CreatedByUserId INT NOT NULL,
    CONSTRAINT FK_Records_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
);
GO
