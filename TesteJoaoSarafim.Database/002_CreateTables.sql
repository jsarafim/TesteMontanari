USE TesteJoaoSarafimDb;
GO

IF OBJECT_ID(N'dbo.Currencies', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Currencies
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Code VARCHAR(3)
            COLLATE Latin1_General_100_BIN2
            NOT NULL,

        CONSTRAINT PK_Currencies
            PRIMARY KEY CLUSTERED (Id),

        CONSTRAINT UQ_Currencies_Code
            UNIQUE (Code),

        CONSTRAINT CK_Currencies_Code
            CHECK
            (
                LEN(Code) = 3
                AND Code NOT LIKE '%[^A-Z]%'
            )
    );
END;
GO

IF OBJECT_ID(N'dbo.ExchangeRates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExchangeRates
    (
        Id INT IDENTITY(1,1) NOT NULL,
        RateDate DATE NOT NULL,
        CurrencyFromId INT NOT NULL,
        CurrencyToId INT NOT NULL,
        Rate DECIMAL(19,8) NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL
            CONSTRAINT DF_ExchangeRates_CreatedAt
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_ExchangeRates
            PRIMARY KEY CLUSTERED (Id),

        CONSTRAINT FK_ExchangeRates_CurrencyFrom
            FOREIGN KEY (CurrencyFromId)
            REFERENCES dbo.Currencies(Id),

        CONSTRAINT FK_ExchangeRates_CurrencyTo
            FOREIGN KEY (CurrencyToId)
            REFERENCES dbo.Currencies(Id),

        CONSTRAINT CK_ExchangeRates_DifferentCurrencies
            CHECK (CurrencyFromId <> CurrencyToId),

        CONSTRAINT CK_ExchangeRates_PositiveRate
            CHECK (Rate > 0)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_ExchangeRates_Date_From_To'
      AND object_id = OBJECT_ID(N'dbo.ExchangeRates')
)
BEGIN
    CREATE UNIQUE INDEX UX_ExchangeRates_Date_From_To
        ON dbo.ExchangeRates
        (
            RateDate,
            CurrencyFromId,
            CurrencyToId
        );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ExchangeRates_From_To_Date'
      AND object_id = OBJECT_ID(N'dbo.ExchangeRates')
)
BEGIN
    CREATE INDEX IX_ExchangeRates_From_To_Date
        ON dbo.ExchangeRates
        (
            CurrencyFromId,
            CurrencyToId,
            RateDate
        )
        INCLUDE (Rate);
END;
GO