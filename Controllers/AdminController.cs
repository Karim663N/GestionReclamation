using System;
using System.Collections.Generic;
using gestiondereclamation.Models;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gestiondereclamation.Controllers
{
    public class AdminController
    {
        private string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public bool Authenticate(string gmail, string password)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.admin WHERE Gmail = @g AND Password = @p", connection))
                {
                    command.Parameters.AddWithValue("@g", gmail);
                    command.Parameters.AddWithValue("@p", password);
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur d'authentification admin: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<Admin> LoadAllAdminsForView()
        {
            List<Admin> admins = new List<Admin>();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT Id, Gmail, Password FROM dbo.admin ORDER BY Id", connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            admins.Add(new Admin
                            {
                                Id = reader.GetInt32(0),
                                Gmail = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Password = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading admins: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return admins;
        }

        public bool SaveAdmin(Admin admin)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    if (admin.Id == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.admin (Gmail, Password) VALUES (@g, @p); SELECT SCOPE_IDENTITY();", connection))
                        {
                            cmd.Parameters.AddWithValue("@g", admin.Gmail ?? string.Empty);
                            cmd.Parameters.AddWithValue("@p", admin.Password ?? string.Empty);
                            var idObj = cmd.ExecuteScalar();
                            admin.Id = idObj != null && idObj != DBNull.Value ? Convert.ToInt32(idObj) : 0;
                            return admin.Id > 0;
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE dbo.admin SET Gmail=@g, Password=@p WHERE Id=@id", connection))
                        {
                            cmd.Parameters.AddWithValue("@id", admin.Id);
                            cmd.Parameters.AddWithValue("@g", admin.Gmail ?? string.Empty);
                            cmd.Parameters.AddWithValue("@p", admin.Password ?? string.Empty);
                            int rows = cmd.ExecuteNonQuery();
                            return rows > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving admin: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
