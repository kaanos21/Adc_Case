using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Adc_Case_Domain.Entities;
using Acd_Case_Data.Repositories.Interfaces;

namespace Acd_Case_Data.Repositories.Methods
{
    public class CarRepositories : ICarRepositories
    {
        private readonly string _connectionString;

        public CarRepositories(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Car>> GetAllAsync()
        {
            var cars = new List<Car>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, LicensePlate, CarName, ActiveWorkingTime, MaintananceTime, IdleTime FROM Car";
                SqlCommand cmd = new SqlCommand(query, conn);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        cars.Add(new Car
                        {
                            Id = (int)reader["Id"],
                            LicensePlate = reader["LicensePlate"].ToString(),
                            CarName = reader["CarName"].ToString(),
                            ActiveWorkingTime = reader["ActiveWorkingTime"] != DBNull.Value ? (decimal)reader["ActiveWorkingTime"] : 0,
                            MaintananceTime = reader["MaintananceTime"] != DBNull.Value ? (decimal)reader["MaintananceTime"] : 0,
                            IdleTime = reader["IdleTime"] != DBNull.Value ? (decimal)reader["IdleTime"] : 0
                        });
                    }
                }
            }

            return cars;
        }

        public async Task<Car> GetByIdAsync(int id)
        {
            Car car = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, LicensePlate, CarName, ActiveWorkingTime, MaintananceTime, IdleTime FROM Car WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        car = new Car
                        {
                            Id = (int)reader["Id"],
                            LicensePlate = reader["LicensePlate"].ToString(),
                            CarName = reader["CarName"].ToString(),
                            ActiveWorkingTime = reader["ActiveWorkingTime"] != DBNull.Value ? (decimal)reader["ActiveWorkingTime"] : 0,
                            MaintananceTime = reader["MaintananceTime"] != DBNull.Value ? (decimal)reader["MaintananceTime"] : 0,
                            IdleTime = reader["IdleTime"] != DBNull.Value ? (decimal)reader["IdleTime"] : 0
                        };
                    }
                }
            }

            return car;
        }

        public async Task AddCarBasicAsync(Car car)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Car (LicensePlate, CarName) 
                                 VALUES (@LicensePlate, @CarName)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@LicensePlate", car.LicensePlate);
                cmd.Parameters.AddWithValue("@CarName", car.CarName);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task AddCarDetailsAsync(Car car)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Car 
                                 SET ActiveWorkingTime = @ActiveWorkingTime,
                                     MaintananceTime = @MaintananceTime,
                                     IdleTime = @IdleTime
                                 WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", car.Id);
                cmd.Parameters.AddWithValue("@ActiveWorkingTime", car.ActiveWorkingTime);
                cmd.Parameters.AddWithValue("@MaintananceTime", car.MaintananceTime);
                cmd.Parameters.AddWithValue("@IdleTime", car.IdleTime);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task UpdateAsync(Car car)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Car 
                                 SET LicensePlate = @LicensePlate,
                                     CarName = @CarName,
                                     ActiveWorkingTime = @ActiveWorkingTime,
                                     MaintananceTime = @MaintananceTime,
                                     IdleTime = @IdleTime
                                 WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", car.Id);
                cmd.Parameters.AddWithValue("@LicensePlate", car.LicensePlate);
                cmd.Parameters.AddWithValue("@CarName", car.CarName);
                cmd.Parameters.AddWithValue("@ActiveWorkingTime", car.ActiveWorkingTime);
                cmd.Parameters.AddWithValue("@MaintananceTime", car.MaintananceTime);
                cmd.Parameters.AddWithValue("@IdleTime", car.IdleTime);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Car WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<Car>> GetActiveTimePercentRawAsync()
        {
            var cars = new List<Car>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT LicensePlate, CarName, ActiveWorkingTime FROM Car";
                SqlCommand cmd = new SqlCommand(query, conn);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        cars.Add(new Car
                        {
                            LicensePlate = reader["LicensePlate"].ToString(),
                            CarName = reader["CarName"].ToString(),
                            ActiveWorkingTime = reader["ActiveWorkingTime"] != DBNull.Value ? (decimal)reader["ActiveWorkingTime"] : 0,
                        });
                    }
                }
            }

            return cars;
        }

        public async Task<List<Car>> GetIdleTimePercentRawAsync()
        {
            var cars = new List<Car>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, LicensePlate, CarName, IdleTime FROM Car";
                SqlCommand cmd = new SqlCommand(query, conn);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        cars.Add(new Car
                        {
                            LicensePlate = reader["LicensePlate"].ToString(),
                            CarName = reader["CarName"].ToString(),
                            IdleTime = reader["IdleTime"] != DBNull.Value ? (decimal)reader["IdleTime"] : 0,
                        });
                    }
                }
            }

            return cars;
        }

    }
}
