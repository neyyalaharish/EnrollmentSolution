using System.Configuration;
using Enrollment.Contracts;
using Enrollment.BusinessRules;
using Enrollment.Data;

namespace Enrollment.WcfService
{
    public class EnrollmentService : IEnrollmentService
    {
        public EnrollmentResponse AddEnrollment(EnrollmentRequest request)
        {
            var rules = new RuleEngine();
            var check = rules.Validate(request);
            if (!check.IsValid)
                return new EnrollmentResponse { Success = false, Message = check.Message };

            var repo = new EnrollmentRepository(ConfigurationManager.ConnectionStrings["EnrollmentDb"].ConnectionString);
            var id = repo.AddEnrollment(request);
            return new EnrollmentResponse { Success = true, EnrollmentId = id, Message = "Created" };
        }

        public EnrollmentResponse GetEnrollment(int id)
        {
            var repo = new EnrollmentRepository(ConfigurationManager.ConnectionStrings["EnrollmentDb"].ConnectionString);
            var rec = repo.GetEnrollmentById(id);
            if (rec == null) return new EnrollmentResponse { Success = false, Message = "Not found" };
            return new EnrollmentResponse { Success = true, Data = rec };
        }
    }
}
