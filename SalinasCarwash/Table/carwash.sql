CREATE TABLE [dbo].[carwash]
(
	[car_ID] INT NOT NULL PRIMARY KEY, 
    [owners_name] NCHAR(20) NULL, 
    [phone_number] INT NULL, 
    [address] NCHAR(20) NULL, 
    [car_model] NCHAR(20) NULL
)
