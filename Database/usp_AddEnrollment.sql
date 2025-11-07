CREATE OR ALTER PROCEDURE dbo.usp_AddEnrollment
    @FirstName NVARCHAR(50),
    @LastName  NVARCHAR(50),
    @DOB       DATE,
    @State     NVARCHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Enrollment (FirstName, LastName, DOB, State)
    VALUES (@FirstName, @LastName, @DOB, @State);

    SELECT SCOPE_IDENTITY() AS EnrollmentId;
END
