CREATE OR ALTER PROCEDURE dbo.usp_GetAllEnrollments
AS
BEGIN
    SET NOCOUNT ON;
    SELECT EnrollmentId, FirstName, LastName, DOB, State, CreatedUtc
    FROM dbo.Enrollment
    ORDER BY CreatedUtc DESC;
END