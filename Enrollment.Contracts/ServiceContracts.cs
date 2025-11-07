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
    }
}
