using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Employee_Management_System.Interfaces;
using Employee_Management_System.Models;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace Employee_Management_System.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            var employees = new List<Employee>();

            try
            {
                using var con = new MySqlConnection(_connectionString);
                await con.OpenAsync();

                using var cmd = new MySqlCommand("SELECT Id, Name, Email, Department, Salary FROM Employees", con);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    employees.Add(new Employee
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        Email = reader.GetString("Email"),
                        Department = reader.GetString("Department"),
                        Salary = reader.GetDecimal("Salary")
                    });
                }
            }
            catch (Exception ex)
            {
                // Log exception (can integrate ILogger)
                throw new Exception("Error fetching employees", ex);
            }

            return employees;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            Employee emp = null;
            try
            {
                using var con = new MySqlConnection(_connectionString);
                await con.OpenAsync();

                using var cmd = new MySqlCommand("SELECT Id, Name, Email, Department, Salary FROM Employees WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    emp = new Employee
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        Email = reader.GetString("Email"),
                        Department = reader.GetString("Department"),
                        Salary = reader.GetDecimal("Salary")
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching employee with Id={id}", ex);
            }

            return emp;
        }

        public async Task AddAsync(Employee emp)
        {
            try
            {
                using var con = new MySqlConnection(_connectionString);
                await con.OpenAsync();

                using var cmd = new MySqlCommand(
                    "INSERT INTO Employees (Name, Email, Department, Salary) VALUES (@Name, @Email, @Department, @Salary)", con);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding employee", ex);
            }
        }

        public async Task UpdateAsync(Employee emp)
        {
            try
            {
                using var con = new MySqlConnection(_connectionString);
                await con.OpenAsync();

                using var cmd = new MySqlCommand(
                    "UPDATE Employees SET Name=@Name, Email=@Email, Department=@Department, Salary=@Salary WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating employee Id={emp.Id}", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                using var con = new MySqlConnection(_connectionString);
                await con.OpenAsync();

                using var cmd = new MySqlCommand("DELETE FROM Employees WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting employee Id={id}", ex);
            }
        }
    }
}
