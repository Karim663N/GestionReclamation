using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Net.Mail;
using System.Configuration;

namespace gestiondereclamation.Forms
{
    public partial class AdminPasswordRecoveryForm1 : Form
    {
        public AdminPasswordRecoveryForm1()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text?.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Veuillez entrer l'email.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string code = GenerateCode();
            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand alterCmd = new SqlCommand("IF COL_LENGTH('dbo.admin','RecoveryCode') IS NULL ALTER TABLE dbo.admin ADD RecoveryCode VARCHAR(50) NULL; IF COL_LENGTH('dbo.admin','RecoveryCodeExpiry') IS NULL ALTER TABLE dbo.admin ADD RecoveryCodeExpiry DATETIME NULL;", connection))
                    {
                        alterCmd.ExecuteNonQuery();
                    }
                    // Verify admin exists
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.admin WHERE Gmail = @email", connection))
                    {
                        checkCmd.Parameters.AddWithValue("@email", email);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("Email administrateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Update recovery code and expiry (10 minutes)
                    string updateQuery = @"UPDATE dbo.admin SET RecoveryCode = @code, RecoveryCodeExpiry = DATEADD(MINUTE, 10, GETDATE()) WHERE Gmail = @email";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@code", code);
                        updateCmd.Parameters.AddWithValue("@email", email);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                SendEmail(email, "Code de réinitialisation", $"Votre code est: {code}\nValide pendant 10 minutes.");
                MessageBox.Show("Code envoyé à l'email spécifié.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'envoi: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateCode()
        {
            var rng = new Random();
            return rng.Next(100000, 999999).ToString();
        }

        private void SendEmail(string to, string subject, string body)
        {
            var host = ConfigurationManager.AppSettings["SmtpHost"];
            var portStr = ConfigurationManager.AppSettings["SmtpPort"];
            var user = ConfigurationManager.AppSettings["SmtpUsername"];
            var pass = ConfigurationManager.AppSettings["SmtpPassword"];
            var enableSslStr = ConfigurationManager.AppSettings["EnableSsl"];

            int port = string.IsNullOrWhiteSpace(portStr) ? 587 : int.Parse(portStr);
            bool enableSsl = string.IsNullOrWhiteSpace(enableSslStr) ? true : bool.Parse(enableSslStr);

            using (var client = new SmtpClient(host, port))
            {
                client.EnableSsl = enableSsl;
                client.Credentials = new System.Net.NetworkCredential(user, pass);

                var mail = new MailMessage(user, to, subject, body);
                client.Send(mail);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string code = txtCode.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Veuillez entrer l'email et le code.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT Id FROM dbo.admin WHERE Gmail = @email AND RecoveryCode = @code AND RecoveryCodeExpiry > GETDATE()";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@code", code);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int adminId = Convert.ToInt32(result);
                            var form2 = new AdminPasswordRecoveryForm2(adminId);
                            form2.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Email ou code incorrect, ou le code a expiré.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la vérification: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdminPasswordRecoveryForm1_Load(object sender, EventArgs e)
        {

        }
    }
}
