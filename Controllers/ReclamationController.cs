using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using System.Configuration;

namespace gestiondereclamation.Controllers
{
    public class ReclamationController
    {
        public string ConnectionString { get; } = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public int GetTotalReclamationsCount()
        {
            string query = "SELECT COUNT(Id) FROM dbo.reclamation";
            return ExecuteScalarQuery(query);
        }

        public int GetResolvedReclamationsCount()
        {
            string query = "SELECT COUNT(Id) FROM dbo.reclamation WHERE resolue = 1";
            return ExecuteScalarQuery(query);
        }

        public int GetUnresolvedReclamationsCount()
        {
            string query = "SELECT COUNT(Id) FROM dbo.reclamation WHERE resolue IN (0, 2, 3)";
            return ExecuteScalarQuery(query);
        }

        public List<Reclamation> GetUnresolvedReclamations()
        {
            string query = "SELECT Id, objet, date, resolue, userid FROM dbo.reclamation WHERE resolue IN (0, 2, 3) ORDER BY date DESC";
            return GetReclamationsList(query);
        }

        public List<Reclamation> GetResolvedReclamations()
        {
            string query = "SELECT Id, objet, date, resolue, userid FROM dbo.reclamation WHERE resolue = 1 ORDER BY date DESC";
            return GetReclamationsList(query);
        }

        // Method to check if a table exists
        private bool TableExists(string tableName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @t", connection))
                {
                    command.Parameters.AddWithValue("@t", tableName);
                    connection.Open();
                    var result = (int)command.ExecuteScalar();
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Method to check if a column exists
        private bool ColumnExists(string tableName, string columnName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @t AND COLUMN_NAME = @c", connection))
                {
                    command.Parameters.AddWithValue("@t", tableName);
                    command.Parameters.AddWithValue("@c", columnName);
                    connection.Open();
                    var result = (int)command.ExecuteScalar();
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // FIXED: Updated method to match the exact table structure and ensure userid is properly handled
        public int AddReclamation(string objet, int userId, string description = "")
        {
            try
            {
                Debug.WriteLine($"AddReclamation called with objet='{objet}', userId={userId}, description='{description}'");

                // First check if the reclamation table exists
                if (!TableExists("reclamation"))
                {
                    Debug.WriteLine("Reclamation table does not exist");
                    MessageBox.Show("La table des réclamations n'existe pas dans la base de données.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }

                // Check if user exists
                if (!UserExists(userId))
                {
                    Debug.WriteLine($"User with ID {userId} does not exist");
                    MessageBox.Show($"L'utilisateur avec l'ID {userId} n'existe pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }

                // Validate objet length (max 100 characters based on table structure)
                if (objet != null && objet.Length > 100)
                {
                    objet = objet.Substring(0, 100);
                    Debug.WriteLine($"Objet truncated to 100 characters: {objet}");
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    // Use a query that matches the table structure exactly
                    // Since resolue has a default value of 0, we don't need to specify it
                    string query = @"
                        INSERT INTO dbo.reclamation(objet, date, userid, description) 
                        VALUES (@objet, @date, @userid, @description); 
                        SELECT SCOPE_IDENTITY();";

                    Debug.WriteLine($"Executing query: {query}");
                    Debug.WriteLine($"Parameters: objet='{objet}', date='{DateTime.Now}', userid={userId}, description='{description}'");

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@objet", string.IsNullOrWhiteSpace(objet) ? (object)DBNull.Value : objet);
                        command.Parameters.AddWithValue("@date", DateTime.Now);
                        command.Parameters.AddWithValue("@userid", userId);
                        command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description);

                        connection.Open();
                        var idObj = command.ExecuteScalar();

                        if (idObj != null && idObj != DBNull.Value)
                        {
                            int newId = Convert.ToInt32(idObj);
                            Debug.WriteLine($"Reclamation added successfully with ID: {newId}");

                            // Verify the insertion
                            VerifyReclamationInsertion(newId);

                            return newId;
                        }
                        else
                        {
                            Debug.WriteLine("Failed to add reclamation - no ID returned");
                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error adding reclamation: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                MessageBox.Show($"Erreur lors de l'ajout de la réclamation: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        // FIXED: Added method to verify reclamation insertion
        private void VerifyReclamationInsertion(int reclamationId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM dbo.reclamation WHERE Id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", reclamationId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Debug.WriteLine("Verified inserted reclamation:");
                                Debug.WriteLine($"ID: {reader["Id"]}");
                                Debug.WriteLine($"Objet: '{reader["objet"]}'");
                                Debug.WriteLine($"Date: '{reader["date"]}'");
                                Debug.WriteLine($"Resolue: '{reader["resolue"]}'");
                                Debug.WriteLine($"User ID: '{reader["userid"]}'");
                                if (reader["description"] != DBNull.Value)
                                {
                                    Debug.WriteLine($"Description: '{reader["description"]}'");
                                }
                            }
                            else
                            {
                                Debug.WriteLine($"Failed to verify reclamation with ID: {reclamationId}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error verifying reclamation insertion: {ex.Message}");
            }
        }

        // FIXED: Added method to check if user exists
        private bool UserExists(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.utilisateur WHERE Id = @userId", connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    Debug.WriteLine($"UserExists check for ID {userId}: {count > 0}");
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking if user exists: {ex.Message}");
                return false;
            }
        }

        // Method to get all reclamations for the DataGridView
        public DataTable GetReclamations()
        {
            var dt = new DataTable();
            try
            {
                // First check if the reclamation table exists
                if (!TableExists("reclamation"))
                {
                    MessageBox.Show("La table des réclamations n'existe pas dans la base de données.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return dt;
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT r.Id, r.objet, r.date, r.resolue, r.userid, u.type_utilisateur, r.description 
                        FROM dbo.reclamation r 
                        LEFT JOIN dbo.utilisateur u ON r.userid = u.Id 
                        ORDER BY r.Id DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        da.Fill(dt);
                        Debug.WriteLine($"Loaded {dt.Rows.Count} reclamations from database");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading reclamations: {ex.Message}");
                MessageBox.Show($"Erreur lors du chargement des réclamations: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // Method to get reclamations by user type using subquery
        public List<Reclamation> GetReclamationsByUserType(string userType)
        {
            List<Reclamation> reclamations = new List<Reclamation>();

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // First, let's check if we have any users of the specified type
                    string checkUsersQuery = "SELECT COUNT(*) FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = LOWER(@userType)";
                    using (SqlCommand checkUsersCmd = new SqlCommand(checkUsersQuery, connection))
                    {
                        checkUsersCmd.Parameters.AddWithValue("@userType", userType);
                        int userCount = (int)checkUsersCmd.ExecuteScalar();

                        Debug.WriteLine($"GetReclamationsByUserType: Found {userCount} users of type '{userType}'");

                        if (userCount == 0)
                        {
                            // Debug: Check what types actually exist in the database
                            string debugQuery = "SELECT DISTINCT type_utilisateur FROM dbo.utilisateur";
                            using (SqlCommand debugCmd = new SqlCommand(debugQuery, connection))
                            {
                                using (var debugReader = debugCmd.ExecuteReader())
                                {
                                    List<string> existingTypes = new List<string>();
                                    while (debugReader.Read())
                                    {
                                        if (!debugReader.IsDBNull(0))
                                            existingTypes.Add(debugReader.GetString(0));
                                    }
                                    Debug.WriteLine($"Available user types in database: {string.Join(", ", existingTypes)}");
                                }
                            }

                            Debug.WriteLine($"WARNING: No users found with type '{userType}'. Available types shown above.");
                            MessageBox.Show($"Aucun utilisateur de type '{userType}' trouvé dans la base de données.",
                                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return reclamations;
                        }
                    }

                    // FIXED: Changed from INNER JOIN to LEFT JOIN to include all reclamations
                    // Also added a direct check on the userid field to handle cases where the user might not exist in the utilisateur table
                    string query = @"
                        SELECT r.Id, r.objet, r.date, r.resolue, r.userid
                        FROM dbo.reclamation r
                        LEFT JOIN dbo.utilisateur u ON r.userid = u.Id
                        WHERE (LOWER(u.type_utilisateur) = LOWER(@userType) OR r.userid IN (
                            SELECT Id FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = LOWER(@userType)
                        ))
                        ORDER BY r.date DESC";

                    Debug.WriteLine($"GetReclamationsByUserType: Executing query for userType='{userType}'");
                    Debug.WriteLine($"Query: {query}");

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userType", userType);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int count = 0;
                            int skippedNulls = 0;

                            while (reader.Read())
                            {
                                int reclamationId = Convert.ToInt32(reader["Id"]);
                                object userIdObj = reader["userid"];

                                // Check if userid is NULL
                                if (userIdObj == null || userIdObj == DBNull.Value)
                                {
                                    skippedNulls++;
                                    Debug.WriteLine($"WARNING: Found NULL userid for reclamation ID={reclamationId}");
                                    continue;
                                }

                                int userId = Convert.ToInt32(userIdObj);

                                reclamations.Add(new Reclamation
                                {
                                    Id = reclamationId,
                                    objet = reader["objet"]?.ToString() ?? string.Empty, // Fixed null reference
                                    date = reader["date"] as DateTime?,
                                    resolue = Convert.ToInt32(reader["resolue"]),
                                    userid = userId
                                });
                                count++;
                                Debug.WriteLine($"Added reclamation ID={reclamationId}, userid={userId}, objet={reader["objet"]?.ToString()}");
                            }

                            Debug.WriteLine($"GetReclamationsByUserType: Total reclamations added: {count}, Skipped NULLs: {skippedNulls}");

                            if (count == 0 && skippedNulls == 0)
                            {
                                Debug.WriteLine($"WARNING: No reclamations found for userType '{userType}'. This might indicate:");
                                Debug.WriteLine($"  1. No reclamations exist for users of this type");
                                Debug.WriteLine($"  2. The userType parameter '{userType}' doesn't match database values");
                                Debug.WriteLine($"  3. All reclamations for this user type have NULL userid");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetReclamationsByUserType: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error getting reclamations by user type: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return reclamations;
        }

        // New method to get all reclamations without filtering by user type
        public List<Reclamation> GetAllReclamations()
        {
            List<Reclamation> reclamations = new List<Reclamation>();

            try
            {
                string query = "SELECT Id, objet, date, resolue, userid FROM dbo.reclamation ORDER BY date DESC";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reclamations.Add(new Reclamation
                            {
                                Id = reader.GetInt32(0),
                                objet = reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Fixed null reference
                                date = reader.IsDBNull(2) ? (DateTime?)null : reader.GetDateTime(2),
                                resolue = reader.GetInt32(3),
                                userid = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetAllReclamations: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error getting all reclamations: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return reclamations;
        }

        // New method to get user email by ID
        public string GetUserEmailById(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT gmail FROM dbo.utilisateur WHERE Id = @userId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        object result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? result.ToString() : null;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user email: {ex.Message}");
                return null;
            }
        }

        // New method to get reclamation details by ID
        public Reclamation GetReclamationById(int reclamationId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, objet, description, resolue, userid FROM dbo.reclamation WHERE Id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", reclamationId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Reclamation
                                {
                                    Id = reader.GetInt32(0),
                                    objet = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                    description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                    resolue = reader.GetInt32(3),
                                    userid = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting reclamation by ID: {ex.Message}");
                return null;
            }
            return null;
        }

        // New method to send email notification
        private void SendEmailNotification(string toEmail, string subject, string body)
        {
            try
            {
                // Get SMTP settings from configuration
                string smtpHost = ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com";
                int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
                string smtpUsername = ConfigurationManager.AppSettings["SmtpUsername"];
                string smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"];
                bool enableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"] ?? "true");

                if (string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
                {
                    Debug.WriteLine("SMTP credentials not configured. Email notification skipped.");
                    return;
                }

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);

                    var mail = new MailMessage(smtpUsername, toEmail, subject, body);
                    mail.IsBodyHtml = false;

                    client.Send(mail);
                    Debug.WriteLine($"Email notification sent to {toEmail}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error sending email notification: {ex.Message}");
                // We don't throw here because email failure shouldn't break the status update
            }
        }

        // Updated UpdateReclamationStatus method with email notification
        public bool UpdateReclamationStatus(int reclamationId, string status, string userType = null)
        {
            try
            {
                int statusValue = 0;
                bool statusValid = false;

                // Normalize the status string for comparison
                string normalizedStatus = status?.Trim() ?? "";

                if (normalizedStatus == "Résolue" || normalizedStatus.Equals("Résolue", StringComparison.OrdinalIgnoreCase))
                {
                    statusValue = 1;
                    statusValid = true;
                }
                else if (normalizedStatus == "En cours" || normalizedStatus.Equals("En cours", StringComparison.OrdinalIgnoreCase))
                {
                    statusValue = 2;
                    statusValid = true;
                }
                else if (normalizedStatus == "Refusée" || normalizedStatus.Equals("Refusée", StringComparison.OrdinalIgnoreCase))
                {
                    statusValue = 3;
                    statusValid = true;
                }

                if (!statusValid)
                {
                    Debug.WriteLine($"UpdateReclamationStatus: Invalid status string '{status}' for ID={reclamationId}");
                    MessageBox.Show($"Statut invalide: '{status}'. Les statuts valides sont: Résolue, En cours, Refusée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Get reclamation details before update for email notification
                Reclamation reclamation = GetReclamationById(reclamationId);
                if (reclamation == null)
                {
                    Debug.WriteLine($"UpdateReclamationStatus: Reclamation with ID {reclamationId} not found");
                    return false;
                }

                // Build query that verifies the reclamation belongs to a user of the specified type
                string query;
                if (!string.IsNullOrEmpty(userType))
                {
                    query = @"
                        UPDATE r
                        SET r.resolue = @status 
                        FROM dbo.reclamation r
                        LEFT JOIN dbo.utilisateur u ON r.userid = u.Id
                        WHERE r.Id = @id 
                        AND (LOWER(u.type_utilisateur) = LOWER(@userType) OR r.userid IN (
                            SELECT Id FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = LOWER(@userType)
                        ))";
                }
                else
                {
                    query = "UPDATE dbo.reclamation SET resolue = @status WHERE Id = @id";
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@status", statusValue);
                    command.Parameters.AddWithValue("@id", reclamationId);
                    if (!string.IsNullOrEmpty(userType))
                    {
                        command.Parameters.AddWithValue("@userType", userType);
                    }

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    Debug.WriteLine($"UpdateReclamationStatus: ID={reclamationId}, Status='{status}' (Value={statusValue}), UserType='{userType}', RowsAffected={rowsAffected}");

                    if (rowsAffected == 0)
                    {
                        if (!string.IsNullOrEmpty(userType))
                        {
                            Debug.WriteLine($"UpdateReclamationStatus: No rows affected for ID={reclamationId}. Reclamation may not exist or may not belong to user type '{userType}'.");
                            MessageBox.Show($"Aucune réclamation trouvée avec l'ID {reclamationId} pour le type d'utilisateur '{userType}'.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            Debug.WriteLine($"UpdateReclamationStatus: No rows affected for ID={reclamationId}. Reclamation may not exist.");
                            MessageBox.Show($"Aucune réclamation trouvée avec l'ID {reclamationId}.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        return false;
                    }

                    // Send email notification if update was successful and we have a user ID
                    if (rowsAffected > 0 && reclamation.userid.HasValue)
                    {
                        string userEmail = GetUserEmailById(reclamation.userid.Value);
                        if (!string.IsNullOrEmpty(userEmail))
                        {
                            string statusText = GetStatusText(statusValue);
                            string subject = $"Mise à jour de votre réclamation: {reclamation.objet}";
                            string body = $"Votre réclamation est {statusText}: {reclamation.objet}: {reclamation.description}";

                            SendEmailNotification(userEmail, subject, body);
                        }
                        else
                        {
                            Debug.WriteLine($"UpdateReclamationStatus: Could not find email for user ID {reclamation.userid.Value}");
                        }
                    }

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"UpdateReclamationStatus Error: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                MessageBox.Show($"Erreur lors de la mise à jour du statut: {ex.Message}", "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Helper method to get status text
        private string GetStatusText(int statusValue)
        {
            switch (statusValue)
            {
                case 0: return "Non résolue";
                case 1: return "Résolue";
                case 2: return "En cours";
                case 3: return "Refusée";
                default: return "Inconnu";
            }
        }

        public bool DeleteReclamations(List<int> reclamationIds)
        {
            try
            {
                bool allSuccess = true;

                foreach (int id in reclamationIds)
                {
                    string query = "DELETE FROM dbo.reclamation WHERE Id = @id";

                    using (SqlConnection connection = new SqlConnection(ConnectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                            allSuccess = false;
                    }
                }

                return allSuccess;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DeleteReclamations Error: {ex.Message}");
                MessageBox.Show($"Error deleting reclamations: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int ExecuteScalarQuery(string query)
        {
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
                Debug.WriteLine($"ExecuteScalarQuery Error: {ex.Message}");
                return 0;
            }
        }

        private List<Reclamation> GetReclamationsList(string query)
        {
            var list = new List<Reclamation>();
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
                            list.Add(new Reclamation
                            {
                                Id = reader.GetInt32(0),
                                objet = reader.IsDBNull(1) ? string.Empty : reader.GetString(1), // Fixed null reference
                                date = reader.IsDBNull(2) ? (DateTime?)null : reader.GetDateTime(2),
                                resolue = reader.GetInt32(3),
                                userid = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetReclamationsList Error: {ex.Message}");
                MessageBox.Show($"Error getting reclamations list: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }
    }
}