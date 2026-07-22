CREATE TABLE [dbo].[Orders]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [cu_name] VARCHAR(50) NULL, 
    [phone_number] BIGINT NOT NULL, 
    [location] VARCHAR(50) NULL, 
    [date] DATE NOT NULL, 
    [size] INT NOT NULL DEFAULT 15, 
    [filling] VARCHAR(50) NOT NULL, 
    [coverage] VARCHAR(50) NOT NULL, 
    [strata] INT NOT NULL DEFAULT 1, 
    [dough] VARCHAR(50) NOT NULL, 
    [price] MONEY NOT NULL
)
