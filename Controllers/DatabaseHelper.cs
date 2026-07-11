
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace gestiondereclamation.Controllers
{
    public class DatabaseHelper
    {
        private string ConnectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING") ?? @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public void TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    Debug.WriteLine("Database connection successful");

                    // Check database name
                    string dbQuery = "SELECT DB_NAME() AS DatabaseName";
                    using (SqlCommand command = new SqlCommand(dbQuery, connection))
                    {
                        string dbName = command.ExecuteScalar()?.ToString() ?? "";
                        Debug.WriteLine($"Connected to database: {dbName}");
                    }

                    // Check table existence
                    string tableQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'utilisateur'";
                    using (SqlCommand command = new SqlCommand(tableQuery, connection))
                    {
                        int tableExists = Convert.ToInt32(command.ExecuteScalar());
                        Debug.WriteLine($"Utilisateur table exists: {tableExists > 0}");
                    }

                    // Check row count
                    string countQuery = "SELECT COUNT(*) FROM utilisateur";
                    using (SqlCommand command = new SqlCommand(countQuery, connection))
                    {
                        int rowCount = Convert.ToInt32(command.ExecuteScalar());
                        Debug.WriteLine($"Utilisateur table row count: {rowCount}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Database connection test failed: {ex.Message}");
                MessageBox.Show($"Database connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM utilisateur ORDER BY Id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                        Debug.WriteLine($"Retrieved {dt.Rows.Count} users from database");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting all users: {ex.Message}");
                MessageBox.Show($"Error getting users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public int CreateUser(string userType, string nom, string prenom, string email, string phone)
        {
            try
            {
                // Trim inputs
                string trimmedType = userType?.Trim() ?? "";
                string trimmedNom = nom?.Trim() ?? "";
                string trimmedPrenom = prenom?.Trim() ?? "";
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";

                Debug.WriteLine($"Creating user: Type='{trimmedType}', Name='{trimmedNom} {trimmedPrenom}', Email='{trimmedEmail}', Phone='{trimmedPhone}'");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // Check if user already exists
                    string checkQuery = "SELECT COUNT(*) FROM utilisateur WHERE LOWER(gmail) = LOWER(@email)";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@email", trimmedEmail);
                        int existingCount = Convert.ToInt32(checkCommand.ExecuteScalar());
                        Debug.WriteLine($"Users with same email: {existingCount}");

                        if (existingCount > 0)
                        {
                            Debug.WriteLine("User with this email already exists");
                            MessageBox.Show("Un utilisateur avec cet email existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return 0;
                        }
                    }

                    // Insert new user
                    string insertQuery = @"
                    INSERT INTO utilisateur (type_utilisateur, nom, prenom, gmail, numtel) 
                    VALUES (@type, @nom, @prenom, @email, @phone);
                    SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@type", trimmedType);
                        command.Parameters.AddWithValue("@nom", trimmedNom);
                        command.Parameters.AddWithValue("@prenom", trimmedPrenom);
                        command.Parameters.AddWithValue("@email", trimmedEmail);
                        command.Parameters.AddWithValue("@phone", trimmedPhone);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int userId = Convert.ToInt32(result);
                            Debug.WriteLine($"User created successfully with ID: {userId}");

                            // Verify the user was inserted
                            VerifyUserInsertion(userId);

                            return userId;
                        }
                        else
                        {
                            Debug.WriteLine("User creation failed - no ID returned");
                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error creating user: {ex.Message}");
                MessageBox.Show($"Error creating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void VerifyUserInsertion(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM utilisateur WHERE Id = @userId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Debug.WriteLine("Verified inserted user:");
                                Debug.WriteLine($"ID: {reader["Id"]}");
                                Debug.WriteLine($"Type: '{reader["type_utilisateur"]}'");
                                Debug.WriteLine($"Name: '{reader["nom"]} {reader["prenom"]}'");
                                Debug.WriteLine($"Email: '{reader["gmail"]}'");
                                Debug.WriteLine($"Phone: '{reader["numtel"]}'");
                            }
                            else
                            {
                                Debug.WriteLine($"Failed to verify user with ID: {userId}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error verifying user insertion: {ex.Message}");
            }
        }

        public int AuthenticateUser(string userType, string email, string phone)
        {
            try
            {
                // Trim inputs
                string trimmedType = userType?.Trim() ?? "";
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";

                Debug.WriteLine($"Authenticating: Type='{trimmedType}', Email='{trimmedEmail}', Phone='{trimmedPhone}'");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // First, let's see all users for debugging
                    DebugAllUsers(connection);

                    string query = @"
                    SELECT Id FROM utilisateur 
                    WHERE LOWER(type_utilisateur) = LOWER(@type) 
                    AND LOWER(gmail) = LOWER(@email) 
                    AND numtel = @phone";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@type", trimmedType);
                        command.Parameters.AddWithValue("@email", trimmedEmail);
                        command.Parameters.AddWithValue("@phone", trimmedPhone);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int userId = Convert.ToInt32(result);
                            Debug.WriteLine($"Authentication successful for user ID: {userId}");
                            return userId;
                        }
                        else
                        {
                            Debug.WriteLine("Authentication failed - user not found");
                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error authenticating user: {ex.Message}");
                MessageBox.Show($"Error authenticating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void DebugAllUsers(SqlConnection connection)
        {
            try
            {
                string query = "SELECT * FROM utilisateur";
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Debug.WriteLine("All users in database:");
                    while (reader.Read())
                    {
                        Debug.WriteLine($"ID: {reader["Id"]}, Type: '{reader["type_utilisateur"]}', Name: '{reader["nom"]} {reader["prenom"]}', Email: '{reader["gmail"]}', Phone: '{reader["numtel"]}'");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error debugging all users: {ex.Message}");
            }
        }
    }
}
