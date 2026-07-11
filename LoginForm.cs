using gestiondereclamation.Controllers;
using gestiondereclamation.Controllers;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace gestiondereclamation
{
    public partial class LoginForm : Form
    {
        private UtilisateurController userController;
        public LoginForm()
        {
            InitializeComponent();
            userController = new UtilisateurController();
            btnLogin.Click += BtnLogin_Click;
            btnCreate.Click += BtnCreate_Click;
            btnReset.Click += BtnReset_Click;
            this.AcceptButton = btnLogin;

            // Test database connection on startup
            TestDatabaseConnection();

            // FIXED: Set the combo box items to non-accented values
            cboType.Items.Clear();
            cboType.Items.Add("etudiant");
            cboType.Items.Add("enseignant");
            if (cboType.Items.Count > 0)
                cboType.SelectedIndex = 0;
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;"))
                {
                    connection.Open();
                    Debug.WriteLine("Database connection successful");

                    // Test a simple query
                    string testQuery = "SELECT @@VERSION";
                    using (SqlCommand command = new SqlCommand(testQuery, connection))
                    {
                        string version = command.ExecuteScalar()?.ToString() ?? "";
                        Debug.WriteLine($"SQL Server version: {version}");
                    }

                    // Check if the utilisateur table exists
                    string tableCheckQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'utilisateur'";
                    using (SqlCommand command = new SqlCommand(tableCheckQuery, connection))
                    {
                        int tableExists = Convert.ToInt32(command.ExecuteScalar());
                        Debug.WriteLine($"Utilisateur table exists: {tableExists > 0}");
                    }

                    // Check the row count
                    string rowCountQuery = "SELECT COUNT(*) FROM dbo.utilisateur";
                    using (SqlCommand command = new SqlCommand(rowCountQuery, connection))
                    {
                        int rowCount = Convert.ToInt32(command.ExecuteScalar());
                        Debug.WriteLine($"Utilisateur table row count: {rowCount}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Database connection test failed: {ex.Message}");
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Veuillez entrer l'email et le mot de passe.", "Informations manquantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Debug.WriteLine($"Login attempt: Email='{email}'");

            int userId = userController.AuthenticateByEmailPassword(email, password);
            if (userId > 0)
            {
                Debug.WriteLine($"Login successful, opening UserRec with user ID: {userId}");
                
                // Verify the user ID before passing it to UserRec
                if (VerifyUserId(userId))
                {
                    var main = new UserRec(userId);
                    main.Show();
                    Hide();
                }
                else
                {
                    Debug.WriteLine($"User ID verification failed for ID: {userId}");
                    MessageBox.Show("Erreur lors de la vérification de l'utilisateur.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Debug.WriteLine("Login failed");
                MessageBox.Show("Utilisateur introuvable. Créez un compte.", "Échec de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // FIXED: Added method to verify user ID
        private bool VerifyUserId(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;"))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.utilisateur WHERE Id = @userId", connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    Debug.WriteLine($"VerifyUserId: User ID {userId} exists: {count > 0}");
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error verifying user ID: {ex.Message}");
                return false;
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            var type = cboType.SelectedItem?.ToString() ?? "";
            var nom = txtNom.Text.Trim();
            var prenom = txtPrenom.Text.Trim();
            var email = txtEmail.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Informations manquantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Debug.WriteLine($"Create account attempt: Type='{type}', Name='{nom} {prenom}', Email='{email}'");

            int id = userController.CreateUserWithPassword(type, nom, prenom, email, phone, password);
            if (id > 0)
            {
                Debug.WriteLine($"Account created successfully with ID: {id}");
                
                // Verify the user ID before passing it to UserRec
                if (VerifyUserId(id))
                {
                    MessageBox.Show($"Compte créé avec succès! ID: {id}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    var main = new UserRec(id);
                    main.Show();
                    Hide();
                }
                else
                {
                    Debug.WriteLine($"User ID verification failed for newly created ID: {id}");
                    MessageBox.Show("Erreur lors de la vérification du compte créé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Debug.WriteLine("Account creation failed");
                MessageBox.Show("Échec de création (email peut-être déjà utilisé).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDebug_Click(object sender, EventArgs e)
        {
            try
            {
                // Let's directly query the database to see all users
                using (SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;"))
                {
                    connection.Open();

                    // Get total count of users
                    int totalCount = 0;
                    string countQuery = "SELECT COUNT(*) FROM dbo.utilisateur";
                    using (SqlCommand countCommand = new SqlCommand(countQuery, connection))
                    {
                        totalCount = Convert.ToInt32(countCommand.ExecuteScalar());
                        Debug.WriteLine($"Total users in database: {totalCount}");
                    }

                    // Get all users
                    string query = "SELECT Id, type_utilisateur, nom, prenom, gmail, numtel FROM dbo.utilisateur ORDER BY Id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        string output = $"Users in database (Total: {totalCount}):\n\n";
                        int userCount = 0;

                        while (reader.Read())
                        {
                            userCount++;
                            output += $"User #{userCount}\n";
                            output += $"ID: {reader["Id"]}\n";
                            output += $"Type: '{reader["type_utilisateur"]}'\n";
                            output += $"Name: '{reader["nom"]} {reader["prenom"]}'\n";
                            output += $"Email: '{reader["gmail"]}'\n";
                            output += $"Phone: '{reader["numtel"]}'\n\n";
                        }

                        output += $"\nTotal users displayed: {userCount}";
                        MessageBox.Show(output, "Database Users");
                        Debug.WriteLine($"Displayed {userCount} out of {totalCount} users");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Debug error: {ex.Message}");
                MessageBox.Show($"Error: {ex.Message}", "Debug Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // Let's directly query the database to get the user count
                using (SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;"))
                {
                    connection.Open();

                    // Get total count of users
                    string countQuery = "SELECT COUNT(*) FROM dbo.utilisateur";
                    using (SqlCommand countCommand = new SqlCommand(countQuery, connection))
                    {
                        int totalCount = Convert.ToInt32(countCommand.ExecuteScalar());
                        MessageBox.Show($"Total users in database: {totalCount}", "User Count", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Debug.WriteLine($"Refresh button clicked. Total users: {totalCount}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void layout_Paint(object sender, PaintEventArgs e)
        {

        }

        private void layout_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            var form = new gestiondereclamation.Forms.UtilisateurPasswordRecoveryForm1();
            form.Show();
        }
    }
}
