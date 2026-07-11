using gestiondereclamation.Controllers;
using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace gestiondereclamation
{
    public partial class Form1 : Form
    {
        // Database connection objects
        private SqlConnection cnx;
        private SqlCommand cmd;
        private SqlDataAdapter adap;
        private int indice;

        // Essential controllers for dashboard
        private ReclamationController _reclamationController;
        private VoteController _voteController;

        // Variable to track selected status
        private string selectedStatus = "En cours";

        // Flag to control database reset
        private bool forceDatabaseReset = false;

        // Import ShellExecute from shell32.dll
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern bool ShellExecute(int hwnd, string lpOperation, string lpFile, string lpParameters, string lpDirectory, int nShowCmd);

        public Form1()
        {
            InitializeComponent();
            _reclamationController = new ReclamationController();
            _voteController = new VoteController();

            // Add event handlers
            btnDashboard.Click += new EventHandler(btnDashboard_Click);
            btnLogout.Click += new EventHandler(btnLogout_Click);
            btnVotes.Click += new EventHandler(btnVotes_Click);
            dataGridView1.CellContentClick += new DataGridViewCellEventHandler(dataGridView1_CellContentClick);
            dataGridView1.CellFormatting += new DataGridViewCellFormattingEventHandler(dataGridView1_CellFormatting);
            dataGridView2.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
            btnResolue.Click += new EventHandler(btnResolue_Click);
            btnEnCours.Click += new EventHandler(btnEnCours_Click);
            btnRefusee.Click += new EventHandler(btnRefusee_Click);
            btnValider.Click += new EventHandler(btnValider_Click);
            btnSupprimer.Click += new EventHandler(btnSupprimer_Click);

            // Add missing event handlers for the reclamation buttons
            btnReclEtud.Click += new EventHandler(btnReclEtud_Click);
            btnReclEns.Click += new EventHandler(btnReclEns_Click);

            // Add Shown event handler to ensure dashboard is loaded after form is displayed
            this.Shown += new EventHandler(Form1_Shown);

            // Add event handler for Visit Us button
            btnVisitUs.Click += new EventHandler(btnVisitUs_Click);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // This event occurs after the form is first displayed
            // We'll use it to ensure the dashboard data is loaded and the button is highlighted
            try
            {
                Debug.WriteLine("Form1_Shown: Ensuring dashboard is loaded");

                // Load dashboard data if not already loaded
                if (dataGridView1.Rows.Count == 0 && dataGridView2.Rows.Count == 0)
                {
                    Debug.WriteLine("DataGridViews are empty, loading dashboard data");
                    LoadDashboardData();
                }

                // Highlight the dashboard button
                HighlightDashboardButton();

                Debug.WriteLine("Form1_Shown completed");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in Form1_Shown: {ex.Message}");
                MessageBox.Show($"Erreur lors du chargement du tableau de bord: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightDashboardButton()
        {
            // Reset all sidebar buttons to default style
            btnDashboard.BackColor = Color.FromArgb(50, 60, 80);
            btnDashboard.ForeColor = Color.White;

            btnReclEtud.BackColor = Color.FromArgb(18, 28, 50);
            btnReclEtud.ForeColor = Color.White;

            btnReclEns.BackColor = Color.FromArgb(18, 28, 50);
            btnReclEns.ForeColor = Color.White;

            btnVotes.BackColor = Color.FromArgb(18, 28, 50);
            btnVotes.ForeColor = Color.White;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Application starting - Form1_Load_1");

                // Only reset database if explicitly requested (e.g., for testing)
                if (forceDatabaseReset)
                {
                    Debug.WriteLine("Force database reset is enabled, resetting database...");
                    ResetDatabase();
                    Debug.WriteLine("Database reset completed");
                }
                else
                {
                    Debug.WriteLine("Database reset skipped - using existing data");
                }

                Debug.WriteLine("Initializing database...");
                if (!InitializeDatabase())
                {
                    MessageBox.Show("Failed to initialize database. The application will now exit.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
                Debug.WriteLine("Database initialization completed");

                Debug.WriteLine("Connecting to database...");
                try
                {
                    cnx = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;");
                    cnx.Open();
                    Debug.WriteLine("Database connection established successfully");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Database connection error: {ex.Message}");
                    MessageBox.Show("Erreur de connexion à la base de données: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Debug.WriteLine("Loading dashboard data...");
                LoadDashboardData();
                Debug.WriteLine("Dashboard data loaded");

                HighlightStatusButton(btnEnCours);
                Debug.WriteLine("Form1_Load_1 completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unhandled exception in Form1_Load_1: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetDatabase()
        {
            try
            {
                Debug.WriteLine("ResetDatabase started");
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Debug.WriteLine("Connected to database for reset");

                    // Drop tables if they exist
                    string dropReclamationQuery = "IF OBJECT_ID('dbo.reclamation', 'U') IS NOT NULL DROP TABLE dbo.reclamation";
                    string dropUtilisateurQuery = "IF OBJECT_ID('dbo.utilisateur', 'U') IS NOT NULL DROP TABLE dbo.utilisateur";
                    string dropAdminQuery = "IF OBJECT_ID('dbo.administrateur', 'U') IS NOT NULL DROP TABLE dbo.administrateur";
                    string dropVotesQuery = "IF OBJECT_ID('dbo.Votes', 'U') IS NOT NULL DROP TABLE dbo.Votes";
                    string dropCommentaireQuery = "IF OBJECT_ID('dbo.commentaire', 'U') IS NOT NULL DROP TABLE dbo.commentaire";

                    Debug.WriteLine("Dropping existing tables...");
                    using (SqlCommand dropReclamationCmd = new SqlCommand(dropReclamationQuery, connection))
                    {
                        dropReclamationCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand dropUtilisateurCmd = new SqlCommand(dropUtilisateurQuery, connection))
                    {
                        dropUtilisateurCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand dropAdminCmd = new SqlCommand(dropAdminQuery, connection))
                    {
                        dropAdminCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand dropVotesCmd = new SqlCommand(dropVotesQuery, connection))
                    {
                        dropVotesCmd.ExecuteNonQuery();
                    }
                    using (SqlCommand dropCommentaireCmd = new SqlCommand(dropCommentaireQuery, connection))
                    {
                        dropCommentaireCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("Tables dropped successfully");

                    // Create utilisateur table
                    Debug.WriteLine("Creating utilisateur table...");
                    string createUtilisateurQuery = @"
                    CREATE TABLE dbo.utilisateur (
                        Id INT PRIMARY KEY IDENTITY,
                        type_utilisateur VARCHAR(50) NULL,
                        nom VARCHAR(50) NULL,
                        prenom VARCHAR(50) NULL,
                        gmail VARCHAR(50) NULL,
                        numtel VARCHAR(20) NULL
                    )";

                    using (SqlCommand createUtilisateurCmd = new SqlCommand(createUtilisateurQuery, connection))
                    {
                        createUtilisateurCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("utilisateur table created");

                    // Insert utilisateur sample data
                    Debug.WriteLine("Inserting utilisateur sample data...");
                    string insertUtilisateurData = @"
                    INSERT INTO dbo.utilisateur (type_utilisateur, nom, prenom, gmail, numtel) VALUES
                    ('etudiant', 'Dupont', 'Jean', 'jean.dupont@example.com', '555-0101'),
                    ('etudiant', 'Martin', 'Marie', 'marie.martin@example.com', '555-0102'),
                    ('enseignant', 'Bernard', 'Pierre', 'pierre.bernard@example.com', '555-0103'),
                    ('enseignant', 'Lefebvre', 'Sophie', 'sophie.lefebvre@example.com', '555-0104')";

                    using (SqlCommand insertUtilisateurCmd = new SqlCommand(insertUtilisateurData, connection))
                    {
                        insertUtilisateurCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("utilisateur sample data inserted");

                    // Create reclamation table with description column
                    Debug.WriteLine("Creating reclamation table...");
                    string createReclamationQuery = @"
                    CREATE TABLE dbo.reclamation (
                        Id INT PRIMARY KEY IDENTITY,
                        objet VARCHAR(100) NULL,
                        description VARCHAR(MAX) NULL,
                        date DATETIME NULL,
                        resolue INT DEFAULT 0,
                        userid INT NULL
                    )";

                    using (SqlCommand createReclamationCmd = new SqlCommand(createReclamationQuery, connection))
                    {
                        createReclamationCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("reclamation table created");

                    // Insert reclamation sample data with matching userids
                    Debug.WriteLine("Inserting reclamation sample data...");
                    string insertReclamationData = @"
                    INSERT INTO dbo.reclamation (objet, description, date, resolue, userid) VALUES
                    ('Note de cours manquante', 'Les notes du cours de mathématiques du 15/10 ne sont pas disponibles en ligne.', GETDATE(), 0, 1),
                    ('Enregistrement d''absence erroné', 'J''ai été marqué absent alors que j''étais présent en cours.', DATEADD(day, -2, GETDATE()), 2, 2),
                    ('Notes de devoir manquantes', 'Mon devoir rendu le 10/10 n''a pas encore de note affichée.', DATEADD(day, -3, GETDATE()), 3, 1),
                    ('Problème saisie module Java', 'Impossible de saisir mon choix de module Java pour le semestre prochain.', DATEADD(day, -10, GETDATE()), 1, 3),
                    ('Erreur Connexion Moodle', 'Je ne peux pas me connecter à la plateforme Moodle depuis 3 jours.', DATEADD(day, -8, GETDATE()), 1, 2),
                    ('Modification de rapport d''activité', 'Demande de modification du rapport d''activité déjà soumis.', DATEADD(day, -12, GETDATE()), 1, 1)";

                    using (SqlCommand insertReclamationCmd = new SqlCommand(insertReclamationData, connection))
                    {
                        insertReclamationCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("reclamation sample data inserted");

                    // Create commentaire table
                    Debug.WriteLine("Creating commentaire table...");
                    string createCommentaireQuery = @"
                    CREATE TABLE dbo.commentaire (
                        Id INT PRIMARY KEY IDENTITY,
                        Comment NVARCHAR(MAX) NOT NULL,
                        IdUser INT NOT NULL,
                        IdRec INT NOT NULL,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                    )";

                    using (SqlCommand createCommentaireCmd = new SqlCommand(createCommentaireQuery, connection))
                    {
                        createCommentaireCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("commentaire table created");

                    // Create administrateur table
                    Debug.WriteLine("Creating administrateur table...");
                    string createAdminTable = @"
                    CREATE TABLE dbo.administrateur (
                        Id INT PRIMARY KEY IDENTITY,
                        nom VARCHAR(50) NULL,
                        prenom VARCHAR(50) NULL,
                        numtel VARCHAR(50) NULL
                    )";

                    using (SqlCommand command = new SqlCommand(createAdminTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("administrateur table created");

                    // Create Votes table
                    Debug.WriteLine("Creating Votes table...");
                    string createVotesTable = @"
                    CREATE TABLE dbo.Votes (
                        Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
                        Proposition NVARCHAR(255) NOT NULL,
                        [Yes] INT NOT NULL DEFAULT 0,
                        [No] INT NOT NULL DEFAULT 0
                    )";

                    using (SqlCommand command = new SqlCommand(createVotesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("Votes table created");

                    // Insert sample data for administrateur and Votes
                    Debug.WriteLine("Inserting administrateur and Votes sample data...");
                    string insertAdminData = @"
                    INSERT INTO dbo.administrateur (nom, prenom, numtel) VALUES
                    ('Smith', 'Alice', '555-0101'),
                    ('Jones', 'Bob', '555-0102'),
                    ('Dupont', 'Jean', '555-0103')";

                    using (SqlCommand command = new SqlCommand(insertAdminData, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string insertVotesData = @"
                    INSERT INTO dbo.Votes (Proposition, [Yes], [No]) VALUES
                    ('Instaurer une semaine de révision avant les examens.', 320, 15),
                    ('Mettre à jour le matériel informatique du laboratoire C#.', 45, 10),
                    ('Ajouter un distributeur automatique de café au 3ème étage.', 150, 200),
                    ('Organiser une journée de reboisement pour les étudiants.', 75, 5)";

                    using (SqlCommand command = new SqlCommand(insertVotesData, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("Sample data inserted for administrateur and Votes");
                }
                Debug.WriteLine("ResetDatabase completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in ResetDatabase: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error resetting database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool InitializeDatabase()
        {
            try
            {
                Debug.WriteLine("InitializeDatabase started");
                string masterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;";

                using (SqlConnection masterConnection = new SqlConnection(masterConnectionString))
                {
                    try
                    {
                        masterConnection.Open();
                        Debug.WriteLine("Connected to master database");

                        // Check if reclamations database exists
                        string checkDbQuery = "SELECT database_id FROM sys.databases WHERE Name = 'reclamations'";
                        using (SqlCommand checkDbCommand = new SqlCommand(checkDbQuery, masterConnection))
                        {
                            object result = checkDbCommand.ExecuteScalar();
                            if (result == null)
                            {
                                Debug.WriteLine("reclamations database does not exist, creating it...");
                                string createDbQuery = "CREATE DATABASE reclamations";
                                using (SqlCommand createDbCommand = new SqlCommand(createDbQuery, masterConnection))
                                {
                                    createDbCommand.ExecuteNonQuery();
                                }
                                Debug.WriteLine("reclamations database created");

                                // If we just created the database, we need to create tables and insert sample data
                                Debug.WriteLine("New database created, initializing with sample data...");
                                InitializeDatabaseTables();
                            }
                            else
                            {
                                Debug.WriteLine("reclamations database already exists");

                                // Check if tables exist and create them if they don't
                                EnsureTablesExist();
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"SQL Server connection error: {ex.Message}");
                        MessageBox.Show($"Cannot connect to SQL Server. Please ensure SQL Server LocalDB is installed and running. Error: {ex.Message}",
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                Debug.WriteLine("InitializeDatabase completed successfully");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in InitializeDatabase: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error initializing database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void InitializeDatabaseTables()
        {
            try
            {
                Debug.WriteLine("InitializeDatabaseTables started");
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Debug.WriteLine("Connected to reclamations database for table initialization");

                    // Create utilisateur table
                    Debug.WriteLine("Creating utilisateur table...");
                    string createUtilisateurQuery = @"
                    CREATE TABLE dbo.utilisateur (
                        Id INT PRIMARY KEY IDENTITY,
                        type_utilisateur VARCHAR(50) NULL,
                        nom VARCHAR(50) NULL,
                        prenom VARCHAR(50) NULL,
                        gmail VARCHAR(50) NULL,
                        numtel VARCHAR(20) NULL
                    )";

                    using (SqlCommand createUtilisateurCmd = new SqlCommand(createUtilisateurQuery, connection))
                    {
                        createUtilisateurCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("utilisateur table created");

                    // Insert utilisateur sample data
                    Debug.WriteLine("Inserting utilisateur sample data...");
                    string insertUtilisateurData = @"
                    INSERT INTO dbo.utilisateur (type_utilisateur, nom, prenom, gmail, numtel) VALUES
                    ('etudiant', 'Dupont', 'Jean', 'jean.dupont@example.com', '555-0101'),
                    ('etudiant', 'Martin', 'Marie', 'marie.martin@example.com', '555-0102'),
                    ('enseignant', 'Bernard', 'Pierre', 'pierre.bernard@example.com', '555-0103'),
                    ('enseignant', 'Lefebvre', 'Sophie', 'sophie.lefebvre@example.com', '555-0104')";

                    using (SqlCommand insertUtilisateurCmd = new SqlCommand(insertUtilisateurData, connection))
                    {
                        insertUtilisateurCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("utilisateur sample data inserted");

                    // Create reclamation table with description column
                    Debug.WriteLine("Creating reclamation table...");
                    string createReclamationQuery = @"
                    CREATE TABLE dbo.reclamation (
                        Id INT PRIMARY KEY IDENTITY,
                        objet VARCHAR(100) NULL,
                        description VARCHAR(MAX) NULL,
                        date DATETIME NULL,
                        resolue INT DEFAULT 0,
                        userid INT NULL
                    )";

                    using (SqlCommand createReclamationCmd = new SqlCommand(createReclamationQuery, connection))
                    {
                        createReclamationCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("reclamation table created");

                    // Insert reclamation sample data with matching userids
                    Debug.WriteLine("Inserting reclamation sample data...");
                    string insertReclamationData = @"
                    INSERT INTO dbo.reclamation (objet, description, date, resolue, userid) VALUES
                    ('Note de cours manquante', 'Les notes du cours de mathématiques du 15/10 ne sont pas disponibles en ligne.', GETDATE(), 0, 1),
                    ('Enregistrement d''absence erroné', 'J''ai été marqué absent alors que j''étais présent en cours.', DATEADD(day, -2, GETDATE()), 2, 2),
                    ('Notes de devoir manquantes', 'Mon devoir rendu le 10/10 n''a pas encore de note affichée.', DATEADD(day, -3, GETDATE()), 3, 1),
                    ('Problème saisie module Java', 'Impossible de saisir mon choix de module Java pour le semestre prochain.', DATEADD(day, -10, GETDATE()), 1, 3),
                    ('Erreur Connexion Moodle', 'Je ne peux pas me connecter à la plateforme Moodle depuis 3 jours.', DATEADD(day, -8, GETDATE()), 1, 2),
                    ('Modification de rapport d''activité', 'Demande de modification du rapport d''activité déjà soumis.', DATEADD(day, -12, GETDATE()), 1, 1)";

                    using (SqlCommand insertReclamationCmd = new SqlCommand(insertReclamationData, connection))
                    {
                        insertReclamationCmd.ExecuteNonQuery();
                    }
                    Debug.WriteLine("reclamation sample data inserted");

                    // Create administrateur table
                    Debug.WriteLine("Creating administrateur table...");
                    string createAdminTable = @"
                    CREATE TABLE dbo.administrateur (
                        Id INT PRIMARY KEY IDENTITY,
                        nom VARCHAR(50) NULL,
                        prenom VARCHAR(50) NULL,
                        numtel VARCHAR(50) NULL
                    )";

                    using (SqlCommand command = new SqlCommand(createAdminTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("administrateur table created");

                    // Create Votes table
                    Debug.WriteLine("Creating Votes table...");
                    string createVotesTable = @"
                    CREATE TABLE dbo.Votes (
                        Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
                        Proposition NVARCHAR(255) NOT NULL,
                        [Yes] INT NOT NULL DEFAULT 0,
                        [No] INT NOT NULL DEFAULT 0
                    )";

                    using (SqlCommand command = new SqlCommand(createVotesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("Votes table created");

                    // Insert sample data for administrateur and Votes
                    Debug.WriteLine("Inserting administrateur and Votes sample data...");
                    string insertAdminData = @"
                    INSERT INTO dbo.administrateur (nom, prenom, numtel) VALUES
                    ('Smith', 'Alice', '555-0101'),
                    ('Jones', 'Bob', '555-0102'),
                    ('Dupont', 'Jean', '555-0103')";

                    using (SqlCommand command = new SqlCommand(insertAdminData, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string insertVotesData = @"
                    INSERT INTO dbo.Votes (Proposition, [Yes], [No]) VALUES
                    ('Instaurer une semaine de révision avant les examens.', 320, 15),
                    ('Mettre à jour le matériel informatique du laboratoire C#.', 45, 10),
                    ('Ajouter un distributeur automatique de café au 3ème étage.', 150, 200),
                    ('Organiser une journée de reboisement pour les étudiants.', 75, 5)";

                    using (SqlCommand command = new SqlCommand(insertVotesData, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Debug.WriteLine("Sample data inserted for administrateur and Votes");
                }
                Debug.WriteLine("InitializeDatabaseTables completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in InitializeDatabaseTables: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error initializing database tables: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureTablesExist()
        {
            try
            {
                Debug.WriteLine("EnsureTablesExist started");
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Debug.WriteLine("Connected to reclamations database for table verification");

                    // Check if utilisateur table exists
                    string checkUtilisateurTable = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'utilisateur' AND TABLE_SCHEMA = 'dbo'";
                    using (SqlCommand command = new SqlCommand(checkUtilisateurTable, connection))
                    {
                        int tableCount = Convert.ToInt32(command.ExecuteScalar());
                        if (tableCount == 0)
                        {
                            Debug.WriteLine("utilisateur table does not exist, creating it...");
                            string createUtilisateurQuery = @"
                            CREATE TABLE dbo.utilisateur (
                                Id INT PRIMARY KEY IDENTITY,
                                type_utilisateur VARCHAR(50) NULL,
                                nom VARCHAR(50) NULL,
                                prenom VARCHAR(50) NULL,
                                gmail VARCHAR(50) NULL,
                                numtel VARCHAR(20) NULL
                            )";

                            using (SqlCommand createUtilisateurCmd = new SqlCommand(createUtilisateurQuery, connection))
                            {
                                createUtilisateurCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("utilisateur table created");

                            // Insert utilisateur sample data
                            Debug.WriteLine("Inserting utilisateur sample data...");
                            string insertUtilisateurData = @"
                            INSERT INTO dbo.utilisateur (type_utilisateur, nom, prenom, gmail, numtel) VALUES
                            ('etudiant', 'Dupont', 'Jean', 'jean.dupont@example.com', '555-0101'),
                            ('etudiant', 'Martin', 'Marie', 'marie.martin@example.com', '555-0102'),
                            ('enseignant', 'Bernard', 'Pierre', 'pierre.bernard@example.com', '555-0103'),
                            ('enseignant', 'Lefebvre', 'Sophie', 'sophie.lefebvre@example.com', '555-0104')";

                            using (SqlCommand insertUtilisateurCmd = new SqlCommand(insertUtilisateurData, connection))
                            {
                                insertUtilisateurCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("utilisateur sample data inserted");
                        }
                    }

                    // Check if reclamation table exists
                    string checkReclamationTable = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'reclamation' AND TABLE_SCHEMA = 'dbo'";
                    using (SqlCommand command = new SqlCommand(checkReclamationTable, connection))
                    {
                        int tableCount = Convert.ToInt32(command.ExecuteScalar());
                        if (tableCount == 0)
                        {
                            Debug.WriteLine("reclamation table does not exist, creating it...");
                            string createReclamationQuery = @"
                            CREATE TABLE dbo.reclamation (
                                Id INT PRIMARY KEY IDENTITY,
                                objet VARCHAR(100) NULL,
                                description VARCHAR(MAX) NULL,
                                date DATETIME NULL,
                                resolue INT DEFAULT 0,
                                userid INT NULL
                            )";

                            using (SqlCommand createReclamationCmd = new SqlCommand(createReclamationQuery, connection))
                            {
                                createReclamationCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("reclamation table created");

                            // Insert reclamation sample data
                            Debug.WriteLine("Inserting reclamation sample data...");
                            string insertReclamationData = @"
                            INSERT INTO dbo.reclamation (objet, description, date, resolue, userid) VALUES
                            ('Note de cours manquante', 'Les notes du cours de mathématiques du 15/10 ne sont pas disponibles en ligne.', GETDATE(), 0, 1),
                            ('Enregistrement d''absence erroné', 'J''ai été marqué absent alors que j''étais présent en cours.', DATEADD(day, -2, GETDATE()), 2, 2),
                            ('Notes de devoir manquantes', 'Mon devoir rendu le 10/10 n''a pas encore de note affichée.', DATEADD(day, -3, GETDATE()), 3, 1),
                            ('Problème saisie module Java', 'Impossible de saisir mon choix de module Java pour le semestre prochain.', DATEADD(day, -10, GETDATE()), 1, 3),
                            ('Erreur Connexion Moodle', 'Je ne peux pas me connecter à la plateforme Moodle depuis 3 jours.', DATEADD(day, -8, GETDATE()), 1, 2),
                            ('Modification de rapport d''activité', 'Demande de modification du rapport d''activité déjà soumis.', DATEADD(day, -12, GETDATE()), 1, 1)";

                            using (SqlCommand insertReclamationCmd = new SqlCommand(insertReclamationData, connection))
                            {
                                insertReclamationCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("reclamation sample data inserted");
                        }
                    }

                    // Check if commentaire table exists
                    string checkCommentaireTable = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'commentaire' AND TABLE_SCHEMA = 'dbo'";
                    using (SqlCommand command = new SqlCommand(checkCommentaireTable, connection))
                    {
                        int tableCount = Convert.ToInt32(command.ExecuteScalar());
                        if (tableCount == 0)
                        {
                            Debug.WriteLine("commentaire table does not exist, creating it...");
                            string createCommentaireQuery = @"
                            CREATE TABLE dbo.commentaire (
                                Id INT PRIMARY KEY IDENTITY,
                                Comment NVARCHAR(MAX) NOT NULL,
                                IdUser INT NOT NULL,
                                IdRec INT NOT NULL,
                                CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                            )";

                            using (SqlCommand createCommentaireCmd = new SqlCommand(createCommentaireQuery, connection))
                            {
                                createCommentaireCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("commentaire table created");
                        }
                    }

                    // Check if administrateur table exists
                    string checkAdminTable = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'administrateur' AND TABLE_SCHEMA = 'dbo'";
                    using (SqlCommand command = new SqlCommand(checkAdminTable, connection))
                    {
                        int tableCount = Convert.ToInt32(command.ExecuteScalar());
                        if (tableCount == 0)
                        {
                            Debug.WriteLine("administrateur table does not exist, creating it...");
                            string createAdminTable = @"
                            CREATE TABLE dbo.administrateur (
                                Id INT PRIMARY KEY IDENTITY,
                                nom VARCHAR(50) NULL,
                                prenom VARCHAR(50) NULL,
                                numtel VARCHAR(50) NULL
                            )";

                            using (SqlCommand createAdminCmd = new SqlCommand(createAdminTable, connection))
                            {
                                createAdminCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("administrateur table created");

                            // Insert administrateur sample data
                            Debug.WriteLine("Inserting administrateur sample data...");
                            string insertAdminData = @"
                            INSERT INTO dbo.administrateur (nom, prenom, numtel) VALUES
                            ('Smith', 'Alice', '555-0101'),
                            ('Jones', 'Bob', '555-0102'),
                            ('Dupont', 'Jean', '555-0103')";

                            using (SqlCommand insertAdminCmd = new SqlCommand(insertAdminData, connection))
                            {
                                insertAdminCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("administrateur sample data inserted");
                        }
                    }

                    // Check if Votes table exists
                    string checkVotesTable = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Votes' AND TABLE_SCHEMA = 'dbo'";
                    using (SqlCommand command = new SqlCommand(checkVotesTable, connection))
                    {
                        int tableCount = Convert.ToInt32(command.ExecuteScalar());
                        if (tableCount == 0)
                        {
                            Debug.WriteLine("Votes table does not exist, creating it...");
                            string createVotesTable = @"
                            CREATE TABLE dbo.Votes (
                                Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
                                Proposition NVARCHAR(255) NOT NULL,
                                [Yes] INT NOT NULL DEFAULT 0,
                                [No] INT NOT NULL DEFAULT 0
                            )";

                            using (SqlCommand createVotesCmd = new SqlCommand(createVotesTable, connection))
                            {
                                createVotesCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("Votes table created");

                            // Insert Votes sample data
                            Debug.WriteLine("Inserting Votes sample data...");
                            string insertVotesData = @"
                            INSERT INTO dbo.Votes (Proposition, [Yes], [No]) VALUES
                            ('Instaurer une semaine de révision avant les examens.', 320, 15),
                            ('Mettre à jour le matériel informatique du laboratoire C#.', 45, 10),
                            ('Ajouter un distributeur automatique de café au 3ème étage.', 150, 200),
                            ('Organiser une journée de reboisement pour les étudiants.', 75, 5)";

                            using (SqlCommand insertVotesCmd = new SqlCommand(insertVotesData, connection))
                            {
                                insertVotesCmd.ExecuteNonQuery();
                            }
                            Debug.WriteLine("Votes sample data inserted");
                        }
                    }
                }
                Debug.WriteLine("EnsureTablesExist completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in EnsureTablesExist: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error ensuring tables exist: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                Debug.WriteLine("LoadDashboardData started");

                // Get reclamation statistics
                int totalComplaints = _reclamationController.GetTotalReclamationsCount();
                int resolvedCount = _reclamationController.GetResolvedReclamationsCount();
                int unresolvedCount = _reclamationController.GetUnresolvedReclamationsCount();

                // Get vote statistics
                int totalVotePropositions = _voteController.GetTotalVotesCount();
                int totalVotesCast = _voteController.GetTotalVotesCast();

                // Update labels with statistics
                lblTotalReclValue.Text = totalComplaints.ToString();
                lblResolvedValue.Text = resolvedCount.ToString();
                lblUnresolvedValue.Text = unresolvedCount.ToString();

                lblVotesValue.Text = $"{totalVotePropositions} ({totalVotesCast})";
                lblVotesTitle.Text = "Votes (Propositions / Votes)";

                // Load unresolved reclamations
                var unresolvedList = _reclamationController.GetUnresolvedReclamations();
                dataGridView1.Columns.Clear();
                dataGridView1.Rows.Clear();

                // Add checkbox column
                DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
                checkboxColumn.HeaderText = "Sélectionner";
                checkboxColumn.Name = "Select";
                checkboxColumn.Width = 50;
                checkboxColumn.TrueValue = true;
                checkboxColumn.FalseValue = false;
                dataGridView1.Columns.Add(checkboxColumn);

                // Add display columns (no visible ID)
                dataGridView1.Columns.Add("Type", "Type");
                dataGridView1.Columns.Add("Description", "Description");
                dataGridView1.Columns.Add("Objet", "Objet");
                dataGridView1.Columns.Add("Date", "Date de soumission");
                dataGridView1.Columns.Add("Etat", "État");

                // Add Commentaires button column
                var btnCommentaires1 = new DataGridViewButtonColumn();
                btnCommentaires1.HeaderText = "Commentaires";
                btnCommentaires1.Name = "colCommentaires1";
                btnCommentaires1.Text = "Commentaires";
                btnCommentaires1.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(btnCommentaires1);

                // Set column widths (reduced sizes)
                dataGridView1.Columns["Type"].Width = 70;
                dataGridView1.Columns["Description"].Width = 160;
                dataGridView1.Columns["Objet"].Width = 100;
                dataGridView1.Columns["Date"].Width = 110;
                dataGridView1.Columns["Etat"].Width = 80;

                // Populate with data
                foreach (var complaint in unresolvedList)
                {
                    string statusText = GetStatusText(complaint.resolue);
                    string description = GetReclamationDescription(complaint.Id);
                    string type = GetUserTypeByUserId(complaint.userid);
                    int rowIndex1 = dataGridView1.Rows.Add(false, type, description, complaint.objet, complaint.date?.ToString("yyyy-MM-dd"), statusText, "Commentaires");
                    dataGridView1.Rows[rowIndex1].Tag = complaint.Id;
                }

                // Load resolved reclamations
                var resolvedList = _reclamationController.GetResolvedReclamations();
                dataGridView2.Columns.Clear();
                dataGridView2.Rows.Clear();

                // Add display columns (no visible ID)
                dataGridView2.Columns.Add("Type", "Type");
                dataGridView2.Columns.Add("Description", "Description");
                dataGridView2.Columns.Add("Objet", "Objet");
                dataGridView2.Columns.Add("Date", "Date de soumission");

                // Add Commentaires button column
                var btnCommentaires2 = new DataGridViewButtonColumn();
                btnCommentaires2.HeaderText = "Commentaires";
                btnCommentaires2.Name = "colCommentaires2";
                btnCommentaires2.Text = "Commentaires";
                btnCommentaires2.UseColumnTextForButtonValue = true;
                dataGridView2.Columns.Add(btnCommentaires2);

                // Set column widths (reduced sizes)
                dataGridView2.Columns["Type"].Width = 70;
                dataGridView2.Columns["Description"].Width = 160;
                dataGridView2.Columns["Objet"].Width = 100;
                dataGridView2.Columns["Date"].Width = 110;

                // Populate with data
                foreach (var complaint in resolvedList)
                {
                    string description = GetReclamationDescription(complaint.Id);
                    string type = GetUserTypeByUserId(complaint.userid);
                    int rowIndex2 = dataGridView2.Rows.Add(
                        type,
                        description,
                        complaint.objet,
                        complaint.date?.ToString("yyyy-MM-dd"),
                        "Commentaires"
                    );
                    dataGridView2.Rows[rowIndex2].Tag = complaint.Id;
                }

                Debug.WriteLine("LoadDashboardData completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in LoadDashboardData: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method to get reclamation description from database
        private string GetReclamationDescription(int reclamationId)
        {
            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT description FROM dbo.reclamation WHERE Id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", reclamationId);
                        object result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? result.ToString() : "";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting reclamation description: {ex.Message}");
                return "";
            }
        }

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

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Etat" && e.RowIndex >= 0)
            {
                string statusText = e.Value as string;
                if (statusText != null)
                {
                    if (statusText == "En cours")
                    {
                        e.CellStyle.ForeColor = Color.Blue;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    }
                    else if (statusText == "Refusée")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Dashboard button clicked");
            LoadDashboardData();
            HighlightDashboardButton();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vous déconnecter?", "Déconnexion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (cnx != null && cnx.State == ConnectionState.Open)
                    cnx.Close();

                Application.Exit();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "Select")
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
                return;
            }

            if (dataGridView1.Columns[e.ColumnIndex].Name == "colCommentaires1")
            {
                var row = dataGridView1.Rows[e.RowIndex];
                if (row.Tag is int reclamationId && reclamationId > 0)
                {
                    int adminId = GetOrCreateAdminUserId();
                    var form = new gestiondereclamation.Forms.CommentaireListForm(reclamationId, adminId);
                    form.Show();
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dataGridView2.Columns[e.ColumnIndex].Name == "colCommentaires2")
            {
                var row = dataGridView2.Rows[e.RowIndex];
                if (row.Tag is int reclamationId && reclamationId > 0)
                {
                    int adminId = GetOrCreateAdminUserId();
                    var form = new gestiondereclamation.Forms.CommentaireListForm(reclamationId, adminId);
                    form.Show();
                }
            }
        }

        private string GetUserTypeByUserId(int? userId)
        {
            try
            {
                if (userId == null) return "";
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SELECT type_utilisateur FROM dbo.utilisateur WHERE Id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", userId.Value);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value ? "" : result.ToString();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user type: {ex.Message}");
                return "";
            }
        }

        private int GetOrCreateAdminUserId()
        {
            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand checkCmd = new SqlCommand("SELECT TOP 1 Id FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = 'admin'", connection))
                    {
                        object res = checkCmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                            return Convert.ToInt32(res);
                    }

                    using (SqlCommand insertCmd = new SqlCommand("INSERT INTO dbo.utilisateur(type_utilisateur, nom, prenom) VALUES('admin', 'Admin', NULL); SELECT SCOPE_IDENTITY();", connection))
                    {
                        object idObj = insertCmd.ExecuteScalar();
                        return idObj != null && idObj != DBNull.Value ? Convert.ToInt32(idObj) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetOrCreateAdminUserId error: {ex.Message}");
                return 0;
            }
        }

        private void cardTotal_Paint(object sender, PaintEventArgs e)
        {
            // Paint event handler implementation goes here
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Implementation for label1 click
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Implementation for label3 click
        }

        private void btnReclEtud_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Opening student reclamations form");
                // Highlight the clicked button
                HighlightSidebarButton(btnReclEtud);

                using (ReclamationsByTypeForm studentForm = new ReclamationsByTypeForm("etudiant"))
                {
                    // Subscribe to the FormClosed event to refresh data when the form is closed
                    studentForm.FormClosed += (s, args) => LoadDashboardData();
                    studentForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error opening student reclamations form: {ex.Message}");
                MessageBox.Show($"Erreur lors de l'ouverture du formulaire des réclamations des étudiants: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReclEns_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Opening teacher reclamations form");
                // Highlight the clicked button
                HighlightSidebarButton(btnReclEns);

                using (ReclamationsByTypeForm teacherForm = new ReclamationsByTypeForm("enseignant"))
                {
                    // Subscribe to the FormClosed event to refresh data when the form is closed
                    teacherForm.FormClosed += (s, args) => LoadDashboardData();
                    teacherForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error opening teacher reclamations form: {ex.Message}");
                MessageBox.Show($"Erreur lors de l'ouverture du formulaire des réclamations des enseignants: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVotes_Click(object sender, EventArgs e)
        {
            try
            {
                Debug.WriteLine("Opening votes form");
                // Highlight the clicked button
                HighlightSidebarButton(btnVotes);

                using (VotesForm votesForm = new VotesForm())
                {
                    votesForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error opening votes form: {ex.Message}");
                MessageBox.Show($"Erreur lors de l'ouverture du formulaire des votes: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightSidebarButton(Button clickedButton)
        {
            // Reset all sidebar buttons to default style
            btnDashboard.BackColor = Color.FromArgb(18, 28, 50);
            btnDashboard.ForeColor = Color.White;

            btnReclEtud.BackColor = Color.FromArgb(18, 28, 50);
            btnReclEtud.ForeColor = Color.White;

            btnReclEns.BackColor = Color.FromArgb(18, 28, 50);
            btnReclEns.ForeColor = Color.White;

            btnVotes.BackColor = Color.FromArgb(18, 28, 50);
            btnVotes.ForeColor = Color.White;

            // Highlight the clicked button
            clickedButton.BackColor = Color.FromArgb(50, 60, 80);
            clickedButton.ForeColor = Color.White;
        }

        private void btnResolue_Click(object sender, EventArgs e)
        {
            selectedStatus = "Résolue";
            HighlightStatusButton(btnResolue);
        }

        private void btnEnCours_Click(object sender, EventArgs e)
        {
            selectedStatus = "En cours";
            HighlightStatusButton(btnEnCours);
        }

        private void btnRefusee_Click(object sender, EventArgs e)
        {
            selectedStatus = "Refusée";
            HighlightStatusButton(btnRefusee);
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            List<int> selectedIds = new List<int>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value))
                {
                    if (row.Tag is int rid && rid > 0)
                        selectedIds.Add(rid);
                }
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins une réclamation.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool allSuccess = true;
            foreach (int id in selectedIds)
            {
                bool success = _reclamationController.UpdateReclamationStatus(id, selectedStatus);
                if (!success)
                    allSuccess = false;
            }

            if (allSuccess)
            {
                MessageBox.Show($"Statut mis à jour avec succès pour {selectedIds.Count} réclamation(s).", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDashboardData();
            }
            else
            {
                MessageBox.Show("Erreur lors de la mise à jour du statut pour certaines réclamations.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            List<int> selectedIds = new List<int>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value))
                {
                    if (row.Tag is int rid && rid > 0)
                        selectedIds.Add(rid);
                }
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins une réclamation.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer {selectedIds.Count} réclamation(s)?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = _reclamationController.DeleteReclamations(selectedIds);

                if (success)
                {
                    MessageBox.Show($"{selectedIds.Count} réclamation(s) supprimée(s) avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDashboardData();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression de certaines réclamations.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void HighlightStatusButton(Button selectedButton)
        {
            btnResolue.BackColor = System.Drawing.Color.White;
            btnResolue.ForeColor = System.Drawing.Color.Black;

            btnEnCours.BackColor = System.Drawing.Color.White;
            btnEnCours.ForeColor = System.Drawing.Color.Black;

            btnRefusee.BackColor = System.Drawing.Color.White;
            btnRefusee.ForeColor = System.Drawing.Color.Black;

            selectedButton.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            selectedButton.ForeColor = System.Drawing.Color.White;
        }

        // Add a method to manually reset the database if needed
        private void btnResetDatabase_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reset the database? This will delete all existing data and restore the initial sample data.",
                "Confirm Database Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ResetDatabase();
                MessageBox.Show("Database has been reset successfully.", "Reset Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDashboardData();
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlInProgress_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Event handler for Visit Us button
        private void btnVisitUs_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://itbs.tn/";

                // Use ShellExecute to open the URL in the default browser
                ShellExecute(0, "open", url, "", "", 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open the link: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}