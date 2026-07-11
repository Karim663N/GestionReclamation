using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using gestiondereclamation.Models;

namespace gestiondereclamation.Controllers
{
    public class CommentaireController
    {
        public string ConnectionString { get; } = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public List<Commentaire> GetCommentairesByReclamationId(int idRec)
        {
            var list = new List<Commentaire>();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT Id, Comment, IdUser, IdRec, CreatedAt FROM dbo.commentaire WHERE IdRec = @id ORDER BY CreatedAt DESC", connection))
                {
                    command.Parameters.AddWithValue("@id", idRec);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Commentaire
                            {
                                Id = reader.GetInt32(0),
                                Comment = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                IdUser = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                                IdRec = reader.IsDBNull(3) ? idRec : reader.GetInt32(3),
                                CreatedAt = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetCommentairesByReclamationId error: {ex.Message}");
            }
            return list;
        }

        public bool AddComment(int idRec, int idUser, string comment)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("INSERT INTO dbo.commentaire (Comment, IdUser, IdRec, CreatedAt) VALUES (@c, @u, @r, GETDATE())", connection))
                {
                    command.Parameters.AddWithValue("@c", comment ?? string.Empty);
                    command.Parameters.AddWithValue("@u", idUser);
                    command.Parameters.AddWithValue("@r", idRec);
                    connection.Open();
                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AddComment error: {ex.Message}");
                return false;
            }
        }
    }
}
