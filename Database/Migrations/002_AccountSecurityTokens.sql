USE PlacementPrepDB;
GO
IF OBJECT_ID('dbo.AccountSecurityTokens','U') IS NULL
BEGIN
    CREATE TABLE dbo.AccountSecurityTokens
    (
        TokenId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AccountSecurityTokens PRIMARY KEY,
        UserId INT NOT NULL,
        Purpose NVARCHAR(30) NOT NULL,
        TokenHash BINARY(32) NOT NULL,
        ExpiresAtUtc DATETIME2 NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_AccountSecurityTokens_Created DEFAULT SYSUTCDATETIME(),
        UsedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_AccountSecurityTokens_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT CK_AccountSecurityTokens_Purpose CHECK(Purpose IN ('VerifyEmail','PasswordReset'))
    );
    CREATE UNIQUE INDEX UX_AccountSecurityTokens_Hash ON dbo.AccountSecurityTokens(TokenHash);
    CREATE INDEX IX_AccountSecurityTokens_UserPurpose ON dbo.AccountSecurityTokens(UserId,Purpose,UsedAtUtc);
END
GO
