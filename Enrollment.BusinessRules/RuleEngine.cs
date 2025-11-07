using System;
using Enrollment.Contracts;

namespace Enrollment.BusinessRules
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public static ValidationResult Ok() => new ValidationResult { IsValid = true };
        public static ValidationResult Fail(string msg) => new ValidationResult { IsValid = false, Message = msg };
    }

    public interface IEnrollmentRule
    {
        ValidationResult Evaluate(EnrollmentRequest request);
    }

    public class AgeValidationRule : IEnrollmentRule
    {
        public ValidationResult Evaluate(EnrollmentRequest request)
        {
            var age = (int)((DateTime.UtcNow - request.DateOfBirth).TotalDays / 365.25);
            return (age >= 18) ? ValidationResult.Ok() : ValidationResult.Fail("Applicant must be 18+.");
        }
    }

    public class StateRestrictionRule : IEnrollmentRule
    {
        public ValidationResult Evaluate(EnrollmentRequest request)
        {
            return request.State == "AA" ? ValidationResult.Fail("State 'AA' not allowed.") : ValidationResult.Ok();
        }
    }

    public class RuleEngine
    {
        private readonly IEnrollmentRule[] _rules = new IEnrollmentRule[]
        {
            new AgeValidationRule(),
            new StateRestrictionRule()
        };

        public ValidationResult Validate(EnrollmentRequest request)
        {
            foreach (var rule in _rules)
            {
                var r = rule.Evaluate(request);
                if (!r.IsValid) return r;
            }
            return ValidationResult.Ok();
        }
    }
}
