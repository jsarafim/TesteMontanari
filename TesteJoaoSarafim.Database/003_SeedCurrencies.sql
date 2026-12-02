USE TesteJoaoSarafimDb;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Currencies
    WHERE Code = 'USD'
)
BEGIN
    INSERT INTO dbo.Currencies (Code)
    VALUES ('USD');
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Currencies
    WHERE Code = 'BRL'
)
BEGIN
    INSERT INTO dbo.Currencies (Code)
    VALUES ('BRL');
END;
GO