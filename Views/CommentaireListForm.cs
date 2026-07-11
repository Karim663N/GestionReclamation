using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace gestiondereclamation.Forms
{
    public partial class CommentaireListForm : Form
    {
        private int _idRec;
        private int _currentUserId;
        private readonly string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        public CommentaireListForm()
        {
            InitializeComponent();
            ApplyBlueStyling();
        }

        public CommentaireListForm(int idRec, int currentUserId)
        {
            InitializeComponent();
            _idRec = idRec;
            _currentUserId = currentUserId;
            ApplyBlueStyling();
            if (!IsDesignMode())
            {
                LoadComments();
            }
        }

        private void LoadComments()
        {
            try
            {
                commentsGrid.Rows.Clear();

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT c.Comment, c.CreatedAt, c.IdUser, u.nom, u.prenom, u.type_utilisateur
                        FROM dbo.commentaire c
                        LEFT JOIN dbo.utilisateur u ON c.IdUser = u.Id
                        WHERE c.IdRec = @idRec
                        ORDER BY c.CreatedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@idRec", _idRec);
                        using (var reader = command.ExecuteReader())
                        {
                            bool any = false;
                            while (reader.Read())
                            {
                                any = true;
                                int idUser = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                                string nom = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                string prenom = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                string type = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                DateTime created = reader.IsDBNull(1) ? DateTime.MinValue : reader.GetDateTime(1);
                                string comment = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                string person = (!string.IsNullOrEmpty(type) && type.Trim().ToLower() == "admin") ? "Admin" : (nom + " " + prenom).Trim();
                                commentsGrid.Rows.Add(person, comment, created.ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (!any)
                            {
                                commentsGrid.Rows.Add("", "Aucun commentaire pour cette réclamation.", "");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des commentaires: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddComment_Click(object sender, EventArgs e)
        {
            var ajoutForm = new AjoutCommentaireForm(_idRec, _currentUserId);
            ajoutForm.FormClosed += (s, args) => LoadComments();
            ajoutForm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CommentaireListForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Commentaires - Réclamation #{_idRec}";
            try
            {
                colDate.DefaultCellStyle.Font = new Font(commentsGrid.Font.FontFamily, 8f);
            }
            catch { }
        }

        private void ApplyBlueStyling()
        {
            this.BackColor = Color.FromArgb(245, 248, 250);
            btnAddComment.BackColor = Color.FromArgb(0, 123, 255);
            btnAddComment.ForeColor = Color.White;
            btnAddComment.FlatStyle = FlatStyle.Flat;
            btnAddComment.FlatAppearance.BorderSize = 0;

            btnClose.BackColor = Color.White;
            btnClose.ForeColor = Color.Black;
        }

        private bool IsDesignMode()
        {
            return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        }
    }
}
