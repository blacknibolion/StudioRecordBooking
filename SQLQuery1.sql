USE StudioRecordBookingDB;
CREATE TABLE dbo.Studios
(
    StudioId INT IDENTITY(1,1) PRIMARY KEY,

    StudioName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(255),

    HourlyRate DECIMAL(18,2),

    IsActive BIT NOT NULL DEFAULT 1
);