IF DB_ID('TOEICDb') IS NULL
BEGIN
    CREATE DATABASE TOEICDb;
END
GO

USE TOEICDb;
GO

IF OBJECT_ID('dbo.AppExams', 'U') IS NULL
CREATE TABLE dbo.AppExams (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(256) NOT NULL,
    Description NVARCHAR(2000) NULL,
    ExamType INT NOT NULL DEFAULT 1,
    DurationMinutes INT NOT NULL DEFAULT 75,
    TotalQuestions INT NOT NULL DEFAULT 100,
    Status INT NOT NULL DEFAULT 0,
    AudioUrl NVARCHAR(500) NULL,
    ThumbnailUrl NVARCHAR(500) NULL,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL,
    LastModificationTime DATETIME2 NULL,
    LastModifierUserId BIGINT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeleterUserId BIGINT NULL,
    DeletionTime DATETIME2 NULL
);
GO

IF OBJECT_ID('dbo.AppExamSessions', 'U') IS NULL
CREATE TABLE dbo.AppExamSessions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExamId INT NOT NULL CONSTRAINT FK_AppExamSessions_AppExams FOREIGN KEY REFERENCES dbo.AppExams(Id) ON DELETE CASCADE,
    SessionName NVARCHAR(256) NOT NULL,
    SessionCode NVARCHAR(50) NULL,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL,
    LastModificationTime DATETIME2 NULL,
    LastModifierUserId BIGINT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeleterUserId BIGINT NULL,
    DeletionTime DATETIME2 NULL
);
GO

IF OBJECT_ID('dbo.AppPassages', 'U') IS NULL
CREATE TABLE dbo.AppPassages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExamId INT NOT NULL CONSTRAINT FK_AppPassages_AppExams FOREIGN KEY REFERENCES dbo.AppExams(Id) ON DELETE CASCADE,
    PartNumber INT NOT NULL,
    Title NVARCHAR(256) NULL,
    Content NVARCHAR(MAX) NULL,
    AudioUrl NVARCHAR(500) NULL,
    ImageUrl NVARCHAR(500) NULL,
    Transcript NVARCHAR(MAX) NULL,
    OrderIndex INT NOT NULL DEFAULT 1,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL,
    LastModificationTime DATETIME2 NULL,
    LastModifierUserId BIGINT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeleterUserId BIGINT NULL,
    DeletionTime DATETIME2 NULL
);
GO

IF OBJECT_ID('dbo.AppQuestions', 'U') IS NULL
CREATE TABLE dbo.AppQuestions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExamId INT NOT NULL CONSTRAINT FK_AppQuestions_AppExams FOREIGN KEY REFERENCES dbo.AppExams(Id) ON DELETE CASCADE,
    PassageId INT NULL CONSTRAINT FK_AppQuestions_AppPassages FOREIGN KEY REFERENCES dbo.AppPassages(Id),
    PartNumber INT NOT NULL,
    SkillType INT NOT NULL DEFAULT 2,
    QuestionNumber INT NOT NULL,
    Content NVARCHAR(2000) NULL,
    OptionA NVARCHAR(500) NOT NULL,
    OptionB NVARCHAR(500) NOT NULL,
    OptionC NVARCHAR(500) NOT NULL,
    OptionD NVARCHAR(500) NULL,
    CorrectAnswer NVARCHAR(10) NOT NULL,
    Explanation NVARCHAR(4000) NULL,
    AudioUrl NVARCHAR(500) NULL,
    ImageUrl NVARCHAR(500) NULL,
    Transcript NVARCHAR(4000) NULL,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL,
    LastModificationTime DATETIME2 NULL,
    LastModifierUserId BIGINT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeleterUserId BIGINT NULL,
    DeletionTime DATETIME2 NULL
);
GO

IF OBJECT_ID('dbo.AppUserExamAttempts', 'U') IS NULL
CREATE TABLE dbo.AppUserExamAttempts (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    UserId BIGINT NOT NULL,
    ExamId INT NOT NULL CONSTRAINT FK_AppUserExamAttempts_AppExams FOREIGN KEY REFERENCES dbo.AppExams(Id),
    ExamSessionId INT NULL CONSTRAINT FK_AppUserExamAttempts_AppExamSessions FOREIGN KEY REFERENCES dbo.AppExamSessions(Id),
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NULL,
    TimeSpentSeconds INT NOT NULL DEFAULT 0,
    Status INT NOT NULL DEFAULT 0,
    ListeningCorrectCount INT NOT NULL DEFAULT 0,
    ReadingCorrectCount INT NOT NULL DEFAULT 0,
    TotalCorrectCount INT NOT NULL DEFAULT 0,
    TotalQuestions INT NOT NULL DEFAULT 100,
    ListeningScore INT NOT NULL DEFAULT 0,
    ReadingScore INT NOT NULL DEFAULT 0,
    TotalScore INT NOT NULL DEFAULT 0,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL,
    LastModificationTime DATETIME2 NULL,
    LastModifierUserId BIGINT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeleterUserId BIGINT NULL,
    DeletionTime DATETIME2 NULL
);
GO

IF OBJECT_ID('dbo.AppUserAnswers', 'U') IS NULL
CREATE TABLE dbo.AppUserAnswers (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    AttemptId BIGINT NOT NULL CONSTRAINT FK_AppUserAnswers_Attempts FOREIGN KEY REFERENCES dbo.AppUserExamAttempts(Id) ON DELETE CASCADE,
    QuestionId INT NOT NULL CONSTRAINT FK_AppUserAnswers_Questions FOREIGN KEY REFERENCES dbo.AppQuestions(Id),
    SelectedAnswer NVARCHAR(10) NULL,
    IsCorrect BIT NOT NULL DEFAULT 0,
    CreationTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CreatorUserId BIGINT NULL
);
GO

-- Seed dữ liệu mẫu nếu chưa có
IF NOT EXISTS (SELECT 1 FROM dbo.AppExams)
BEGIN
    INSERT INTO dbo.AppExams (Title, Description, ExamType, DurationMinutes, TotalQuestions, Status)
    VALUES
        (N'TOEIC Reading - Test 1', N'Đề thi đọc hiểu TOEIC 100 câu (Part 5, 6, 7)', 3, 75, 100, 1),
        (N'TOEIC Reading - Test 2', N'Đề thi đọc hiểu TOEIC 100 câu (Part 5, 6, 7)', 3, 75, 100, 1);

    INSERT INTO dbo.AppExamSessions (ExamId, SessionName, SessionCode, StartTime, EndTime, IsActive)
    VALUES
        (1, N'Ca thi sáng 21/12 - Phòng A101', N'TOEIC-2026-01', SYSDATETIME(), DATEADD(HOUR, 2, SYSDATETIME()), 1);
END
GO
