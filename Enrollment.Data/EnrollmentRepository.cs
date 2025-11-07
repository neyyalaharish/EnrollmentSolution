using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Enrollment.Contracts;

namespace Enrollment.Data
{
    public class EnrollmentRepository
    {
        private readonly string _conn;

        public EnrollmentRepository(string connString)
        {
            _conn = connString;
        }

        public int AddEnrollment(EnrollmentRequest request)
        {
            using (var cn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("usp_AddEnrollment", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FirstName", request.FirstName);
                cmd.Parameters.AddWithValue("@LastName", request.LastName);
                cmd.Parameters.AddWithValue("@DOB", request.DateOfBirth);
                cmd.Parameters.AddWithValue("@State", request.State);
                cn.Open();
                var id = Convert.ToInt32(cmd.ExecuteScalar());
                return id;
            }
        }

        public EnrollmentRecord GetEnrollmentById(int id)
        {
            using (var cn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("usp_GetEnrollmentById", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EnrollmentId", id);
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new EnrollmentRecord
                    {
                        EnrollmentId = rd.GetInt32(0),
                        FirstName = rd.GetString(1),
                        LastName = rd.GetString(2),
                        DateOfBirth = rd.GetDateTime(3),
                        State = rd.GetString(4),
                        CreatedUtc = rd.GetDateTime(5)
                    };
                }
            }
        }
    }
}
