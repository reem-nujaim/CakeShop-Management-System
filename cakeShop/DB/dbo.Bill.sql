CREATE TABLE [dbo].[Bill]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [product_id] INT NOT NULL, 
    [name] VARCHAR(50) NOT NULL, 
    [describtion] VARCHAR(50) NOT NULL, 
    [quantity] INT NOT NULL, 
    [price_once] MONEY NOT NULL, 
    [total] MONEY NOT NULL, 
    CONSTRAINT [FK_product_Tobill] FOREIGN KEY ([product_id]) REFERENCES [Products]([Id]) 
)
