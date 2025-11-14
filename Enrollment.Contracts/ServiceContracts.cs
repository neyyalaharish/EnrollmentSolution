using System.Collections.Generic;
using System.ServiceModel;

namespace Enrollment.Contracts
{
    [ServiceContract]
    public interface IEnrollmentService
    {
        [OperationContract]
        EnrollmentResponse AddEnrollment(EnrollmentRequest request);

        [OperationContract]
        EnrollmentResponse GetEnrollment(int id);

        [OperationContract]
        List<EnrollmentRecord> GetAllEnrollments();

        [OperationContract]
        EnrollmentResponse UpdateEnrollment(int id, EnrollmentRequest request);

        [OperationContract]
        EnrollmentResponse DeleteEnrollment(int id);
    }
}