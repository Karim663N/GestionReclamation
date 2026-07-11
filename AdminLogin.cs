using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace gestiondereclamation
{
    public partial class AdminLogin : Form
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM dbo.admin WHERE Gmail = @email AND Password = @password";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(command.ExecuteScalar());

                        if (count > 0)
                        {
                            // Login successful
                            MessageBox.Show("Connexion réussie!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Open the admin form (Form1)
                            Form1 adminForm = new Form1();
                            adminForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            // Login failed
                            MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de connexion: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Close the form and return to the home screen
            Home homeForm = new Home();
            homeForm.Show();
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            var form = new gestiondereclamation.Forms.AdminPasswordRecoveryForm1();
            form.Show();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            // Allow pressing Enter to login
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
