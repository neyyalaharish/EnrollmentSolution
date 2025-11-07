CREATE OR ALTER PROCEDURE dbo.usp_GetEnrollmentById
    @EnrollmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT EnrollmentId, FirstName, LastName, DOB, State, CreatedUtc
    FROM dbo.Enrollment
    WHERE EnrollmentId = @EnrollmentId;
END
