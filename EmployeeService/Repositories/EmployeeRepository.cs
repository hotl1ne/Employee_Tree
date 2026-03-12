using EmployeeService.Extenstions;
using EmployeeService.Interfaces;
using EmployeeService.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace EmployeeService.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString;

        public void EnableEmployee(int id, int enable)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand(EmployeeQueries.UPDATE_EMPLOYEES_STATUS, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@enable", enable);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Employee> GetEmployee(int id)
        {
            List<Employee> allEmployees = new List<Employee>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand(EmployeeQueries.SELECT_ALL_EMPLOYEES, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allEmployees.Add(new Employee
                            {
                                ID = (int)reader["ID"],
                                Name = reader["Name"].ToString(),
                                ManagerID = reader["ManagerID"] as int?,
                                Enable = Convert.ToBoolean(reader["Enable"])
                            });
                        }
                    }
                }
            }

            return allEmployees;
        }
    }
}