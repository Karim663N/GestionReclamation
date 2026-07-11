
using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace gestiondereclamation.Controllers
{
    public class DatabaseInitializer
    {
        private string ConnectionString { get; } = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public void InitializeDatabase()
        {
            try
            {
                Debug.WriteLine("Initializing database...");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    Debug.WriteLine("Database connection opened successfully");

                    // Create utilisateur table if it doesn't exist
                    string createUtilisateurTable = @"
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'utilisateur')
                    BEGIN
                        CREATE TABLE [dbo].[utilisateur] (
                            [Id]               INT          IDENTITY (1, 1) NOT NULL,
                            [type_utilisateur] VARCHAR (50) NULL,
                            [nom]              VARCHAR (50) NULL,
                            [prenom]           VARCHAR (50) NULL,
                            [gmail]            VARCHAR (50) NULL,
                            [numtel]           VARCHAR (20) NULL,
                            PRIMARY KEY CLUSTERED ([Id] ASC)
                        )
                        PRINT 'utilisateur table created'
                    END
                    ELSE
                        PRINT 'utilisateur table already exists'";

                    using (SqlCommand command = new SqlCommand(createUtilisateurTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create reclamation table if it doesn't exist
                    string createReclamationTable = @"
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'reclamation')
                    BEGIN
                        CREATE TABLE [dbo].[reclamation] (
                            [Id]         INT          IDENTITY (1, 1) NOT NULL,
                            [objet]      VARCHAR (255) NULL,
                            [date]       DATETIME     NULL,
                            [resolue]    INT          NULL,
                            [userid]     INT          NULL,
                            [description] TEXT         NULL,
                            PRIMARY KEY CLUSTERED ([Id] ASC)
                        )
                        PRINT 'reclamation table created'
                    END
                    ELSE
                        PRINT 'reclamation table already exists'";

                    using (SqlCommand command = new SqlCommand(createReclamationTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    Debug.WriteLine("Database initialization completed");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Database initialization error: {ex.Message}");
                MessageBox.Show($"Erreur lors de l'initialisation de la base de données: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}