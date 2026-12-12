USE [DigisureERP]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PasswordResetRequest]
(
    [RequestId] INT IDENTITY(1,1) NOT NULL,

    [Username] NVARCHAR(200) NOT NULL,

    [PasswordHash] NVARCHAR(500) NOT NULL,

    [CreatedAt] DATETIME NOT NULL
        CONSTRAINT [DF_PasswordResetRequest_CreatedAt]
        DEFAULT (GETDATE()),

    [Status] INT NOT NULL
        CONSTRAINT [DF_PasswordResetRequest_Status]
        DEFAULT (0),

    CONSTRAINT [PK_PasswordResetRequest]
        PRIMARY KEY CLUSTERED
        (
            [RequestId] ASC
        )
)
ON [PRIMARY]
GO

-- Status:
-- 0 = Raised
-- 1 = Consumed

EXEC sys.sp_addextendedproperty
    @name = N'MS_Description',
    @value = N'0 = Raised, 1 = Consumed',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PasswordResetRequest',
    @level2type = N'COLUMN',
    @level2name = N'Status';
GO

-- Only one active (Raised) request is allowed per username
CREATE UNIQUE INDEX [UX_PasswordResetRequest_Raised_Username]
ON [dbo].[PasswordResetRequest] ([Username])
WHERE [Status] = 0;
GO