using System;
using System.Runtime.Serialization;

namespace Enrollment.Contracts
{
    [DataContract]
    public class EnrollmentRequest
    {
        [DataMember] public string FirstName { get; set; }
        [DataMember] public string LastName { get; set; }
        [DataMember] public DateTime DateOfBirth { get; set; }
        [DataMember] public string State { get; set; }
    }

    [DataContract]
    public class EnrollmentRecord
    {
        [DataMember] public int EnrollmentId { get; set; }
        [DataMember] public string FirstName { get; set; }
        [DataMember] public string LastName { get; set; }
        [DataMember] public DateTime DateOfBirth { get; set; }
        [DataMember] public string State { get; set; }
        [DataMember] public DateTime CreatedUtc { get; set; }
    }

    [DataContract]
    public class EnrollmentResponse
    {
        [DataMember] public bool Success { get; set; }
        [DataMember] public string Message { get; set; }
        [DataMember] public int EnrollmentId { get; set; }
        [DataMember] public EnrollmentRecord Data { get; set; }
    }
}
