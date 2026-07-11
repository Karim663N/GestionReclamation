using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gestiondereclamation.Forms
{
    public partial class UtilisateurPasswordRecoveryForm2 : Form
    {
        private int _utilisateurId;

        public UtilisateurPasswordRecoveryForm2(int utilisateurId)
        {
            InitializeComponent();
            _utilisateurId = utilisateurId;
        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE dbo.utilisateur SET Password = @pwd, RecoveryCode = NULL, RecoveryCodeExpiry = NULL WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@pwd", newPassword);
                        cmd.Parameters.AddWithValue("@id", _utilisateurId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Mot de passe mis à jour avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Mise à jour impossible (utilisateur introuvable).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
