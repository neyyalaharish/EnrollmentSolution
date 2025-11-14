using System.Collections.Generic;
using Enrollment.Contracts;
using Enrollment.BusinessRules;
using Enrollment.Data;
using System.Configuration;

namespace Enrollment.WcfService
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly EnrollmentRepository _repo;

        public EnrollmentService()
        {
            var conn = ConfigurationManager.ConnectionStrings["EnrollmentDb"].ConnectionString;
            _repo = new EnrollmentRepository(conn);
        }

        public EnrollmentResponse AddEnrollment(EnrollmentRequest request)
        {
            // ... existing unchanged ...
        }

        public EnrollmentResponse GetEnrollment(int id)
        {
            // ... existing unchanged ...
        }

        public List<EnrollmentRecord> GetAllEnrollments()
        {
            return _repo.GetAllEnrollments();
        }

        public EnrollmentResponse UpdateEnrollment(int id, EnrollmentRequest request)
        {
            var rules = new RuleEngine();
            var check = rules.Validate(request);
            if (!check.IsValid)
                return new EnrollmentResponse { Success = false, Message = check.Message };

            var updated = _repo.UpdateEnrollment(id, request);
            if (updated == null)
                return new EnrollmentResponse { Success = false, Message = "Not found" };

            return new EnrollmentResponse { Success = true, Data = updated, Message = "Updated" };
        }

        public EnrollmentResponse DeleteEnrollment(int id)
        {
            try
            {
                _repo.DeleteEnrollment(id);
                return new EnrollmentResponse { Success = true, Message = "Deleted" };
            }
            catch
            {
                return new EnrollmentResponse { Success = false, Message = "Not found or could not delete" };
            }
        }
    }
}