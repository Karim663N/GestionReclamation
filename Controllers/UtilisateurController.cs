// In sprint1/Controllers/UtilisateurController.cs

using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace gestiondereclamation.Controllers
{
    public class UtilisateurController
    {
        // FIXED: Changed from sprint1DB to reclamations
        private string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        // Get all utilisateurs
        public List<Utilisateur> GetAllUtilisateurs()
        {
            List<Utilisateur> utilisateurs = new List<Utilisateur>();
            string query = "SELECT Id, type_utilisateur, nom, prenom, gmail, numtel FROM dbo.utilisateur ORDER BY nom, prenom";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            utilisateurs.Add(new Utilisateur
                            {
                                Id = reader.GetInt32(0),
                                type_utilisateur = reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Fixed null reference
                                nom = reader.IsDBNull(2) ? string.Empty : reader.GetString(2), // Fixed null reference
                                prenom = reader.IsDBNull(3) ? string.Empty : reader.GetString(3), // Fixed null reference
                                gmail = reader.IsDBNull(4) ? string.Empty : reader.GetString(4), // Fixed null reference
                                numtel = reader.IsDBNull(5) ? string.Empty : reader.GetString(5) // Fixed null reference
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error getting utilisateurs: {ex.Message}");
            }
            return utilisateurs;
        }

        // Get utilisateur by ID
        public Utilisateur GetUtilisateurById(int id)
        {
            string query = "SELECT Id, type_utilisateur, nom, prenom, gmail, numtel FROM dbo.utilisateur WHERE Id = @id";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Utilisateur
                            {
                                Id = reader.GetInt32(0),
                                type_utilisateur = reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Fixed null reference
                                nom = reader.IsDBNull(2) ? string.Empty : reader.GetString(2), // Fixed null reference
                                prenom = reader.IsDBNull(3) ? string.Empty : reader.GetString(3), // Fixed null reference
                                gmail = reader.IsDBNull(4) ? string.Empty : reader.GetString(4), // Fixed null reference
                                numtel = reader.IsDBNull(5) ? string.Empty : reader.GetString(5) // Fixed null reference
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error getting utilisateur by ID: {ex.Message}");
            }
            return null;
        }

        // Get utilisateurs by type
        public List<Utilisateur> GetUtilisateursByType(string typeUtilisateur)
        {
            List<Utilisateur> utilisateurs = new List<Utilisateur>();
            string query = "SELECT Id, type_utilisateur, nom, prenom, gmail, numtel FROM dbo.utilisateur WHERE type_utilisateur = @type ORDER BY nom, prenom";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type", typeUtilisateur);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            utilisateurs.Add(new Utilisateur
                            {
                                Id = reader.GetInt32(0),
                                type_utilisateur = reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Fixed null reference
                                nom = reader.IsDBNull(2) ? string.Empty : reader.GetString(2), // Fixed null reference
                                prenom = reader.IsDBNull(3) ? string.Empty : reader.GetString(3), // Fixed null reference
                                gmail = reader.IsDBNull(4) ? string.Empty : reader.GetString(4), // Fixed null reference
                                numtel = reader.IsDBNull(5) ? string.Empty : reader.GetString(5) // Fixed null reference
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error getting utilisateurs by type: {ex.Message}");
            }
            return utilisateurs;
        }

        // Add new utilisateur
        public bool AddUtilisateur(Utilisateur utilisateur)
        {
            try
            {
                string query = @"
                INSERT INTO dbo.utilisateur (type_utilisateur, nom, prenom, gmail, numtel)
                VALUES (@type_utilisateur, @nom, @prenom, @gmail, @numtel);
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type_utilisateur", utilisateur.type_utilisateur ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@nom", utilisateur.nom ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@prenom", utilisateur.prenom ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@gmail", utilisateur.gmail ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@numtel", utilisateur.numtel ?? (object)DBNull.Value);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newId))
                    {
                        utilisateur.Id = newId;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error adding utilisateur: {ex.Message}");
            }
            return false;
        }

        // Update utilisateur
        public bool UpdateUtilisateur(Utilisateur utilisateur)
        {
            try
            {
                string query = @"
                UPDATE dbo.utilisateur 
                SET type_utilisateur = @type_utilisateur,
                    nom = @nom,
                    prenom = @prenom,
                    gmail = @gmail,
                    numtel = @numtel
                WHERE Id = @id";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", utilisateur.Id);
                    command.Parameters.AddWithValue("@type_utilisateur", utilisateur.type_utilisateur ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@nom", utilisateur.nom ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@prenom", utilisateur.prenom ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@gmail", utilisateur.gmail ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@numtel", utilisateur.numtel ?? (object)DBNull.Value);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error updating utilisateur: {ex.Message}");
            }
            return false;
        }

        // Delete utilisateur
        public bool DeleteUtilisateur(int id)
        {
            try
            {
                string query = "DELETE FROM dbo.utilisateur WHERE Id = @id";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error deleting utilisateur: {ex.Message}");
            }
            return false;
        }

        // Get count of utilisateurs by type
        public int GetUtilisateurCountByType(string typeUtilisateur)
        {
            string query = "SELECT COUNT(*) FROM dbo.utilisateur WHERE type_utilisateur = @type";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type", typeUtilisateur);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error getting utilisateur count by type: {ex.Message}");
            }
            return 0;
        }

        // Get total count of utilisateurs
        public int GetTotalUtilisateurCount()
        {
            string query = "SELECT COUNT(*) FROM dbo.utilisateur";

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine($"Error getting total utilisateur count: {ex.Message}");
            }
            return 0;
        }

        // Method to get all users (from old file)
        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM dbo.utilisateur ORDER BY Id";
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

        // Method to debug the last user added (from old file)
        public void DebugLastUser()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // Get the last inserted user
                    string query = "SELECT TOP 1 * FROM dbo.utilisateur ORDER BY Id DESC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Debug.WriteLine("Last user in database:");
                            Debug.WriteLine($"ID: {reader["Id"]}");
                            Debug.WriteLine($"Type: {reader["type_utilisateur"]}");
                            Debug.WriteLine($"Name: {reader["nom"]} {reader["prenom"]}");
                            Debug.WriteLine($"Email: {reader["gmail"]}");
                            Debug.WriteLine($"Phone: {reader["numtel"]}");
                        }
                        else
                        {
                            Debug.WriteLine("No users found in database");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DebugLastUser error: {ex.Message}");
            }
        }

        // Method to authenticate user (from old file)
        public int AuthenticateUser(string userType, string email, string phone)
        {
            try
            {
                // Trim inputs to remove extra spaces
                string trimmedType = userType?.Trim() ?? "";
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";

                Debug.WriteLine($"Authenticating: Type='{trimmedType}', Email='{trimmedEmail}', Phone='{trimmedPhone}'");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT Id FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = LOWER(@userType) AND LOWER(gmail) = LOWER(@email) AND numtel = @phone", connection))
                {
                    command.Parameters.AddWithValue("@userType", trimmedType);
                    command.Parameters.AddWithValue("@email", trimmedEmail);
                    command.Parameters.AddWithValue("@phone", trimmedPhone);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        int userId = Convert.ToInt32(result);
                        Debug.WriteLine($"Authentication successful for user ID: {userId}");
                        return userId;
                    }
                    else
                    {
                        Debug.WriteLine("Authentication failed: user not found");

                        // Debug: Check if user exists with different case
                        using (SqlCommand debugCommand = new SqlCommand("SELECT type_utilisateur, gmail, numtel FROM dbo.utilisateur", connection))
                        using (SqlDataReader reader = debugCommand.ExecuteReader())
                        {
                            Debug.WriteLine("Users in database:");
                            while (reader.Read())
                            {
                                Debug.WriteLine($"Type: {reader["type_utilisateur"]}, Email: {reader["gmail"]}, Phone: {reader["numtel"]}");
                            }
                        }
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Authentication error: {ex.Message}");
                MessageBox.Show($"Erreur lors de l'authentification: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public int AuthenticateByEmailPassword(string email, string password)
        {
            try
            {
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPassword = password?.Trim() ?? "";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT Id FROM dbo.utilisateur WHERE LOWER(gmail) = LOWER(@email) AND Password = @password", connection))
                {
                    command.Parameters.AddWithValue("@email", trimmedEmail);
                    command.Parameters.AddWithValue("@password", trimmedPassword);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'authentification: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        // Method to create user (from old file)
        public int CreateUser(string userType, string nom, string prenom, string email, string phone)
        {
            try
            {
                // Trim inputs to remove extra spaces
                string trimmedType = userType?.Trim() ?? "";
                string trimmedNom = nom?.Trim() ?? "";
                string trimmedPrenom = prenom?.Trim() ?? "";
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";

                Debug.WriteLine($"Creating user: Type='{trimmedType}', Name='{trimmedNom} {trimmedPrenom}', Email='{trimmedEmail}', Phone='{trimmedPhone}'");

                // FIXED: Convert accented characters to non-accented equivalents
                string normalizedType = NormalizeUserType(trimmedType);
                Debug.WriteLine($"Normalized user type: '{normalizedType}' (original: '{trimmedType}')");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("INSERT INTO dbo.utilisateur(type_utilisateur, nom, prenom, gmail, numtel) VALUES (@userType, @nom, @prenom, @email, @phone); SELECT SCOPE_IDENTITY();", connection))
                {
                    command.Parameters.AddWithValue("@userType", normalizedType);
                    command.Parameters.AddWithValue("@nom", trimmedNom);
                    command.Parameters.AddWithValue("@prenom", trimmedPrenom);
                    command.Parameters.AddWithValue("@email", trimmedEmail);
                    command.Parameters.AddWithValue("@phone", trimmedPhone);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        int userId = Convert.ToInt32(result);
                        Debug.WriteLine($"User created successfully with ID: {userId}");

                        // Debug the last user to verify it was added correctly
                        DebugLastUser();

                        return userId;
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"User creation error: {ex.Message}");
                MessageBox.Show($"Erreur lors de la création de l'utilisateur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public int CreateUserWithPassword(string userType, string nom, string prenom, string email, string phone, string password)
        {
            try
            {
                string trimmedType = userType?.Trim() ?? "";
                string trimmedNom = nom?.Trim() ?? "";
                string trimmedPrenom = prenom?.Trim() ?? "";
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";
                string trimmedPassword = password?.Trim() ?? "";

                string normalizedType = NormalizeUserType(trimmedType);

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("INSERT INTO dbo.utilisateur(type_utilisateur, nom, prenom, gmail, numtel, Password) VALUES (@userType, @nom, @prenom, @email, @phone, @password); SELECT SCOPE_IDENTITY();", connection))
                {
                    command.Parameters.AddWithValue("@userType", normalizedType);
                    command.Parameters.AddWithValue("@nom", trimmedNom);
                    command.Parameters.AddWithValue("@prenom", trimmedPrenom);
                    command.Parameters.AddWithValue("@email", trimmedEmail);
                    command.Parameters.AddWithValue("@phone", trimmedPhone);
                    command.Parameters.AddWithValue("@password", trimmedPassword);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création de l'utilisateur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        // Method to normalize user type (from old file)
        private string NormalizeUserType(string userType)
        {
            if (string.IsNullOrEmpty(userType))
                return userType;

            // Convert to lowercase first
            string normalized = userType.ToLower();

            // Replace accented characters with non-accented equivalents
            normalized = normalized.Replace("étudiant", "etudiant");
            normalized = normalized.Replace("enseignant", "enseignant");

            // For more comprehensive accent removal, we can use a simpler approach
            // since we only need to handle specific cases
            return normalized;
        }

        // Method to check if user exists (from old file)
        public bool UserExists(string email, string phone)
        {
            try
            {
                string trimmedEmail = email?.Trim() ?? "";
                string trimmedPhone = phone?.Trim() ?? "";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.utilisateur WHERE LOWER(gmail) = LOWER(@email) AND numtel = @phone", connection))
                {
                    command.Parameters.AddWithValue("@email", trimmedEmail);
                    command.Parameters.AddWithValue("@phone", trimmedPhone);

                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    Debug.WriteLine($"User exists check: Email='{trimmedEmail}', Phone='{trimmedPhone}', Count={count}");
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"User existence check error: {ex.Message}");
                return false;
            }
        }
    }
}
