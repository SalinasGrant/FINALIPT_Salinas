CREATE PROCEDURE [dbo].[CreateCarwash]
	@car_ID INT  = NULL, 
    @owners_name NCHAR(20) = NULL, 
    @phone_number INT  = NULL, 
    @address NCHAR(20) = NULL, 
    @car_model NCHAR (20) = NULL
	
AS
BEGIN 
     INSERT INTO [dbo].[carwash] ([car_ID], [owners_name], [phone_number], [address], [car_model])
     VALUES (@car_ID, @owners_name, @phone_number, @address, @car_model);
END
