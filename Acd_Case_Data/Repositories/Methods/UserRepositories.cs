using Adc_Case_Domain.Entities;
using Acd_Case_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Acd_Case_Data.Repositories.Methods
{
    public class UserRepositories : IUserRepositories
    {
        private readonly string _connectionString;

        public UserRepositories(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            try
            {
                var users = new List<User>();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT Id, UserName, FirstName, LastName, Password, Role, Email FROM [User]";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    await conn.OpenAsync();
                    var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        users.Add(new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserName = reader["UserName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString(),
                            Email = reader["Email"].ToString()
                        });
                    }
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception("GetAllUsersAsync failed: " + ex.Message);
            }
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            try
            {
                User user = null;

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT Id, UserName, FirstName, LastName, Password, Role, Email FROM [User] WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);

                    await conn.OpenAsync();
                    var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        user = new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserName = reader["UserName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString(),
                            Email = reader["Email"].ToString()
                        };
                    }
                }

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("GetUserByIdAsync failed: " + ex.Message);
            }
        }

        public async Task AddUserAsync(User user)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO [User] (UserName, FirstName, LastName, Password, Role, Email) 
                                     VALUES (@UserName, @FirstName, @LastName, @Password, @Role, @Email)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserName", user.UserName);
                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", user.LastName);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@Role", user.Role);
                    cmd.Parameters.AddWithValue("@Email", user.Email);

                    await conn.OpenAsync();
                    int affectedRows = await cmd.ExecuteNonQueryAsync();
                    if (affectedRows == 0)
                        throw new Exception("Insert operation failed.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("AddUserAsync failed: " + ex.Message);
            }
        }

        public async Task LoginAsync(string username, string password)
        {
            try
            {
                bool userExists = false;

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT COUNT(1) FROM [User] WHERE UserName=@UserName AND Password=@Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserName", username);
                    cmd.Parameters.AddWithValue("@Password", password); 

                    await conn.OpenAsync();
                    var result = await cmd.ExecuteScalarAsync();
                    userExists = Convert.ToInt32(result) > 0;
                }

                if (!userExists)
                    throw new Exception("Invalid username or password");
            }
            catch (Exception ex)
            {
                throw new Exception("LoginAsync failed: " + ex.Message);
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"UPDATE [User] SET UserName=@UserName, FirstName=@FirstName, LastName=@LastName, 
                                     Password=@Password, Role=@Role, Email=@Email WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserName", user.UserName);
                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", user.LastName);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@Role", user.Role);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Id", user.Id);

                    await conn.OpenAsync();
                    int affectedRows = await cmd.ExecuteNonQueryAsync();
                    if (affectedRows == 0)
                        throw new Exception("Update operation failed.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("UpdateUserAsync failed: " + ex.Message);
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "DELETE FROM [User] WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);

                    await conn.OpenAsync();
                    int affectedRows = await cmd.ExecuteNonQueryAsync();
                    if (affectedRows == 0)
                        throw new Exception("Delete operation failed.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DeleteUserAsync failed: " + ex.Message);
            }
        }

    }
}
