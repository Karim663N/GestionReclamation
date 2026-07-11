using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gestiondereclamation.Forms
{
    public partial class AjoutCommentaireForm : Form
    {
        private int _idRec;
        private int _currentUserId;
        private readonly string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public AjoutCommentaireForm()
        {
            InitializeComponent();
        }

        public AjoutCommentaireForm(int idRec, int currentUserId)
        {
            InitializeComponent();
            _idRec = idRec;
            _currentUserId = currentUserId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Veuillez entrer un commentaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO dbo.commentaire (Comment, IdUser, IdRec, CreatedAt)
                        VALUES (@comment, @idUser, @idRec, @createdAt)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@comment", txtComment.Text);
                        command.Parameters.AddWithValue("@idUser", _currentUserId);
                        command.Parameters.AddWithValue("@idRec", _idRec);
                        command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Commentaire ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout du commentaire: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AjoutCommentaireForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Ajouter un commentaire - Réclamation #{_idRec}";
        }
    }
}
