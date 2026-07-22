CREATE TABLE [dbo].[Products]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(100, 1), 
    [product_name] VARCHAR(50) NOT NULL, 
    [type] VARBINARY(50) NOT NULL, 
    [addition] VARCHAR(50) NULL, 
    [quantity] INT NOT NULL, 
    [price] MONEY NOT NULL
)
