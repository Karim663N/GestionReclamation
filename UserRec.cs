using gestiondereclamation.Controllers;
using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace gestiondereclamation
{
    public partial class UserRec : Form
    {
        private ReclamationController reclamationController;
        private UtilisateurController utilisateurController;
        private int rowCounter = 1;
        private int currentUserId;
        private string currentUserType = string.Empty;

        public UserRec(int userId)
        {
            InitializeComponent();
            reclamationController = new ReclamationController();
            utilisateurController = new UtilisateurController();
            currentUserId = userId;

            btnAjouter.Click += BtnAjouter_Click;
            dgvReclamations.CellContentClick += dgvReclamations_CellContentClick;

            // Get user type
            currentUserType = GetUserType(userId) ?? string.Empty;
            Debug.WriteLine($"UserRec initialized with userId={userId}, userType={currentUserType}");

            // Verify user exists in database
            if (!VerifyUserExists(userId))
            {
                Debug.WriteLine($"User with ID {userId} does not exist in database");
                MessageBox.Show($"L'utilisateur avec l'ID {userId} n'existe pas dans la base de données.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            SetPlaceholder(txtObjet, "Objet de la réclamation");
            SetPlaceholder(txtDescription, "Détail de la réclamation");
            HeaderPanel_Resize(this, EventArgs.Empty);
            LoadReclamations();

            // Hide user type selection and ID input since we're logged in
            lblUserType.Visible = false;
            cboUserType.Visible = false;
            lblIdentifiant.Visible = false;
            txtIdentifiant.Visible = false;
        }

        // FIXED: Added method to verify user exists
        private bool VerifyUserExists(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(reclamationController.ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.utilisateur WHERE Id = @userId", connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    Debug.WriteLine($"VerifyUserExists: User ID {userId} exists: {count > 0}");
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error verifying user exists: {ex.Message}");
                return false;
            }
        }

        private string GetUserType(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(reclamationController.ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT type_utilisateur FROM dbo.utilisateur WHERE Id = @userId", connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    string userType = result?.ToString() ?? string.Empty;
                    Debug.WriteLine($"GetUserType: User ID {userId} has type '{userType}'");
                    return userType;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user type: {ex.Message}");
                MessageBox.Show($"Erreur lors de la récupération du type d'utilisateur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void HeaderPanel_Resize(object sender, EventArgs e)
        {
            if (headerLabel != null && headerPanel != null)
            {
                headerLabel.Location = new Point((headerPanel.Width - headerLabel.Width) / 2, (headerPanel.Height - headerLabel.Height) / 2);
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("BtnAjouter_Click called");

            var obj = txtObjet.Text;
            var desc = txtDescription.Text;

            Debug.WriteLine($"Objet: '{obj}', Description: '{desc}'");

            if (IsPlaceholder(txtObjet) || string.IsNullOrWhiteSpace(obj))
            {
                Debug.WriteLine("Empty objet field");
                MessageBox.Show("Veuillez entrer un objet pour la réclamation.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get description if it's not a placeholder
            string description = IsPlaceholder(txtDescription) ? "" : desc;

            Debug.WriteLine($"Adding reclamation: objet='{obj}', userId={currentUserId}, description='{description}'");

            // Double-check that the user exists before adding the reclamation
            if (!VerifyUserExists(currentUserId))
            {
                Debug.WriteLine($"User with ID {currentUserId} does not exist in database");
                MessageBox.Show($"L'utilisateur avec l'ID {currentUserId} n'existe pas dans la base de données.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Add the reclamation with the current user ID
            int newId = reclamationController.AddReclamation(obj, currentUserId, description);

            Debug.WriteLine($"AddReclamation returned ID: {newId}");

            if (newId > 0)
            {
                MessageBox.Show($"Réclamation ajoutée avec succès! ID: {newId}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReclamations(); // Refresh the DataGridView
            }
            else
            {
                Debug.WriteLine("Failed to add reclamation");
                MessageBox.Show("Erreur lors de l'ajout de la réclamation.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Clear form fields
            txtObjet.Text = "";
            txtDescription.Text = "";

            // Reset placeholders
            ResetPlaceholder(txtObjet, "Objet de la réclamation");
            ResetPlaceholder(txtDescription, "Détail de la réclamation");
        }

        private void CboUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblIdentifiant.Text = cboUserType.SelectedIndex == 0 ? "Matricule Étudiant" : "Identifiant Enseignant";
        }

        private void LoadReclamations()
        {
            Debug.WriteLine("LoadReclamations called");
            
            var dt = reclamationController.GetReclamations();
            dgvReclamations.Rows.Clear();
            rowCounter = 1;

            // Check if we have data
            if (dt == null || dt.Rows.Count == 0)
            {
                Debug.WriteLine("No reclamations found");
                // Don't show message box here as it might be normal to have no reclamations initially
                return;
            }

            Debug.WriteLine($"Found {dt.Rows.Count} reclamations");

            foreach (DataRow r in dt.Rows)
            {
                var type = r["type_utilisateur"] == DBNull.Value ? "" : r["type_utilisateur"].ToString();
                var objet = r["objet"] == DBNull.Value ? "" : r["objet"].ToString();
                var description = r["description"] == DBNull.Value ? "" : r["description"].ToString();
                var statusValue = r["resolue"] == DBNull.Value ? -1 : Convert.ToInt32(r["resolue"]);
                var statusText = GetStatusText(statusValue);
                int id = r["Id"] == DBNull.Value ? 0 : Convert.ToInt32(r["Id"]);

                Debug.WriteLine($"Adding row: {rowCounter}, {type}, {objet}, {statusText} (id={id})");

                int rowIndex = dgvReclamations.Rows.Add(rowCounter++, type, objet, description, statusText, "Commentaires");
                dgvReclamations.Rows[rowIndex].Tag = id;
            }
        }

        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.ForeColor = Color.Gray;
            tb.Text = placeholder;
            tb.GotFocus += (s, e) =>
            {
                if (IsPlaceholder(tb))
                {
                    tb.Text = "";
                    tb.ForeColor = Color.Black;
                }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = placeholder;
                    tb.ForeColor = Color.Gray;
                }
            };
        }

        private bool IsPlaceholder(TextBox tb)
        {
            var ph = tb.Tag as string ?? "";
            return tb.Text == ph && tb.ForeColor == Color.Gray;
        }

        private void ResetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;
        }

        private void dgvReclamations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var column = dgvReclamations.Columns[e.ColumnIndex];
                if (column.Name == "colMessages")
                {
                    var row = dgvReclamations.Rows[e.RowIndex];
                    if (row.Tag is int reclamationId && reclamationId > 0)
                    {
                        var form = new gestiondereclamation.Forms.CommentaireListForm(reclamationId, currentUserId);
                        form.Show();
                    }
                    else
                    {
                        MessageBox.Show("ID de réclamation introuvable pour cette ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtnVotes_Click(object sender, EventArgs e)
        {
            var listForm = new VoteList(currentUserId, currentUserType);
            listForm.Show();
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

        private void leftCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
