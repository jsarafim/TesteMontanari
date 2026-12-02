USE master;
GO

IF DB_ID(N'TesteJoaoSarafimDb') IS NULL
BEGIN
    CREATE DATABASE TesteJoaoSarafimDb;
END;
GO