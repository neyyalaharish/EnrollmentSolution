using System;
using System.Collections.Generic;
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
            // ... existing code unchanged ...
        }

        public EnrollmentRecord GetEnrollmentById(int id)
        {
            // ... existing code unchanged ...
        }

        public List<EnrollmentRecord> GetAllEnrollments()
        {
            var list = new List<EnrollmentRecord>();
            using (var cn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("usp_GetAllEnrollments", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new EnrollmentRecord
                        {
                            EnrollmentId = rd.GetInt32(0),
                            FirstName = rd.GetString(1),
                            LastName = rd.GetString(2),
                            DateOfBirth = rd.GetDateTime(3),
                            State = rd.GetString(4),
                            CreatedUtc = rd.GetDateTime(5)
                        });
                    }
                }
            }
            return list;
        }

        public EnrollmentRecord UpdateEnrollment(int id, EnrollmentRequest request)
        {
            using (var cn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("usp_UpdateEnrollment", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EnrollmentId", id);
                cmd.Parameters.AddWithValue("@FirstName", request.FirstName);
                cmd.Parameters.AddWithValue("@LastName", request.LastName);
                cmd.Parameters.AddWithValue("@DOB", request.DateOfBirth);
                cmd.Parameters.AddWithValue("@State", request.State);

                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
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
                    return null;
                }
            }
        }

        public void DeleteEnrollment(int id)
        {
            using (var cn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("usp_DeleteEnrollment", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EnrollmentId", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}