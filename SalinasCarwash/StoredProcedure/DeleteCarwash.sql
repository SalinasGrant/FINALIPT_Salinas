CREATE PROCEDURE [dbo].[DeleteCarwash]
    @car_ID INT
AS
BEGIN
    DELETE FROM [dbo].[carwash]
    WHERE car_ID = @car_ID;
END
