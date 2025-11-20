CREATE PROCEDURE [dbo].[UpdateTshrt]
    @car_ID INT  = NULL, 
    @owners_name NCHAR(20) = NULL, 
    @phone_number INT  = NULL, 
    @address NCHAR(20) = NULL, 
    @car_model NCHAR (20) = NULL
AS
BEGIN
    UPDATE [dbo].[carwash]
    SET 
        [owners_name] = @owners_name,
        [phone_number] = @phone_number,
        [address] = @address,
        [car_model] = car_model
    WHERE [car_ID] = @car_ID;
END
