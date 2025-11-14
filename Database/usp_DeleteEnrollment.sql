CREATE OR ALTER PROCEDURE dbo.usp_DeleteEnrollment
    @EnrollmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Enrollment
    WHERE EnrollmentId = @EnrollmentId;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Enrollment not found', 1;
END