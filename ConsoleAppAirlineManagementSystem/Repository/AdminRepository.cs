using ConsoleAppAirlineManagementSystem.DatabaseHelper;
using ConsoleAppAirlineManagementSystem.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAirlineManagementSystem.Repository
{
    public class AdminRepository : IAdminRepository
    {
        public AdminModel Login(string username, string password)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_AdminLogin", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new AdminModel
                    {
                        AdminId = (int)reader["AdminId"],
                        Username = reader["Username"].ToString()
                    };
                }
            }
            return null; // Login Failed
        }
    }
}