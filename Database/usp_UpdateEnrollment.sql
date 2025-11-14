CREATE OR ALTER PROCEDURE dbo.usp_UpdateEnrollment
    @EnrollmentId INT,
    @FirstName NVARCHAR(50),
    @LastName  NVARCHAR(50),
    @DOB       DATE,
    @State     NVARCHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Enrollment
    SET FirstName = @FirstName,
        LastName = @LastName,
        DOB = @DOB,
        State = @State
    WHERE EnrollmentId = @EnrollmentId;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Enrollment not found', 1;

    SELECT EnrollmentId, FirstName, LastName, DOB, State, CreatedUtc
    FROM dbo.Enrollment
    WHERE EnrollmentId = @EnrollmentId;
END