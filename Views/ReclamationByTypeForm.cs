using gestiondereclamation.Controllers;
using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace gestiondereclamation
{
    public partial class ReclamationsByTypeForm : Form
    {
        private ReclamationController _reclamationController;
        private string _userType;
        private string selectedStatus = "En cours";

        public ReclamationsByTypeForm(string userType)
        {
            InitializeComponent();
            _reclamationController = new ReclamationController();
            _userType = userType;

            this.Text = userType == "etudiant" ? "Réclamations des Étudiants" : "Réclamations des Enseignants";
            lblTitle.Text = this.Text;

            // Add event handlers for the new buttons
            btnResolue.Click += new EventHandler(btnResolue_Click);
            btnEnCours.Click += new EventHandler(btnEnCours_Click);
            btnRefusee.Click += new EventHandler(btnRefusee_Click);
            btnValider.Click += new EventHandler(btnValider_Click);
            btnSupprimer.Click += new EventHandler(btnSupprimer_Click);
            btnRefresh.Click += new EventHandler(btnRefresh_Click);

            // Add event handler for DataGridView checkbox clicks
            dataGridViewReclamations.CellContentClick += new DataGridViewCellEventHandler(dataGridViewReclamations_CellContentClick);
            dataGridViewReclamations.CurrentCellDirtyStateChanged += new EventHandler(dataGridViewReclamations_CurrentCellDirtyStateChanged);
            dataGridViewReclamations.CellFormatting += new DataGridViewCellFormattingEventHandler(dataGridViewReclamations_CellFormatting);

            // Highlight the default status button
            HighlightStatusButton(btnEnCours);
        }

        private void ReclamationsByTypeForm_Load_1(object sender, EventArgs e)
        {
            LoadReclamationsByUserType();
        }

        private void LoadReclamationsByUserType()
        {
            try
            {
                Debug.WriteLine($"LoadReclamationsByUserType called for userType: {_userType}");

                // Clear the DataGridView first to ensure a fresh load
                dataGridViewReclamations.DataSource = null;
                dataGridViewReclamations.Columns.Clear();
                dataGridViewReclamations.Rows.Clear();

                // Get fresh data from the database
                List<Reclamation> reclamations = _reclamationController.GetReclamationsByUserType(_userType);
                Debug.WriteLine($"Retrieved {reclamations.Count} reclamations for userType: {_userType}");

                // If no reclamations found for this user type, try to get all reclamations and filter by user type
                if (reclamations.Count == 0)
                {
                    Debug.WriteLine($"No reclamations found for userType: {_userType}, trying alternative approach");

                    // Get all reclamations
                    List<Reclamation> allReclamations = _reclamationController.GetAllReclamations();
                    Debug.WriteLine($"Retrieved {allReclamations.Count} total reclamations");

                    // Get user IDs for the specified user type
                    List<int> userIds = GetUserIdsByType(_userType);
                    Debug.WriteLine($"Found {userIds.Count} user IDs for type: {_userType}");

                    // Filter reclamations by user IDs
                    foreach (var reclamation in allReclamations)
                    {
                        if (reclamation.userid.HasValue && userIds.Contains(reclamation.userid.Value))
                        {
                            reclamations.Add(reclamation);
                            Debug.WriteLine($"Added reclamation ID={reclamation.Id} with userid={reclamation.userid}");
                        }
                    }

                    Debug.WriteLine($"After filtering, found {reclamations.Count} reclamations for userType: {_userType}");
                }

                // Add checkbox column
                DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
                checkboxColumn.HeaderText = "Sélectionner";
                checkboxColumn.Name = "Select";
                checkboxColumn.Width = 50;
                checkboxColumn.TrueValue = true;
                checkboxColumn.FalseValue = false;
                dataGridViewReclamations.Columns.Add(checkboxColumn);

                // Add other columns
                dataGridViewReclamations.Columns.Add("Id", "ID");
                dataGridViewReclamations.Columns.Add("Description", "Description");
                dataGridViewReclamations.Columns.Add("Objet", "Objet");
                dataGridViewReclamations.Columns.Add("Date", "Date de soumission");
                dataGridViewReclamations.Columns.Add("Etat", "État");

                // Add Commentaires button column
                var btnCommentaires = new DataGridViewButtonColumn();
                btnCommentaires.HeaderText = "Commentaires";
                btnCommentaires.Name = "colCommentairesType";
                btnCommentaires.Text = "Commentaires";
                btnCommentaires.UseColumnTextForButtonValue = true;
                dataGridViewReclamations.Columns.Add(btnCommentaires);

                // Grid styling and column sizing to show full text
                dataGridViewReclamations.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridViewReclamations.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridViewReclamations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dataGridViewReclamations.EnableHeadersVisualStyles = false;
                dataGridViewReclamations.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                dataGridViewReclamations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dataGridViewReclamations.RowTemplate.Height = 32;

                dataGridViewReclamations.Columns["Id"].Width = 45;
                dataGridViewReclamations.Columns["Objet"].Width = 120;
                dataGridViewReclamations.Columns["Date"].Width = 100;
                dataGridViewReclamations.Columns["Etat"].Width = 90;
                dataGridViewReclamations.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridViewReclamations.Columns["Description"].Width = 180;
                dataGridViewReclamations.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                // Populate with data
                foreach (Reclamation reclamation in reclamations)
                {
                    string statusText = GetStatusText(reclamation.resolue);
                    // Get description from database
                    string description = GetReclamationDescription(reclamation.Id);

                    Debug.WriteLine($"Adding reclamation to DataGridView: ID={reclamation.Id}, Objet={reclamation.objet}, Status={statusText}");

                    int rowIndex = dataGridViewReclamations.Rows.Add(
                        false,
                        reclamation.Id,
                        description, // Added description
                        reclamation.objet,
                        reclamation.date?.ToString("yyyy-MM-dd"),
                        statusText,
                        "Commentaires"
                    );
                    dataGridViewReclamations.Rows[rowIndex].Tag = reclamation.Id;
                }

                lblCount.Text = $"Total: {reclamations.Count} réclamation(s)";

                if (reclamations.Count == 0)
                {
                    MessageBox.Show($"Aucune réclamation trouvée pour les {_userType}s.",
                        "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Debug.WriteLine($"LoadReclamationsByUserType completed for userType: {_userType}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in LoadReclamationsByUserType: {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"Erreur lors du chargement des réclamations: {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method to get user IDs by user type
        private List<int> GetUserIdsByType(string userType)
        {
            List<int> userIds = new List<int>();

            try
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id FROM dbo.utilisateur WHERE LOWER(type_utilisateur) = LOWER(@userType)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userType", userType);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0))
                                {
                                    userIds.Add(reader.GetInt32(0));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetUserIdsByType: {ex.Message}");
            }

            return userIds;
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Refresh button clicked");
            LoadReclamationsByUserType();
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
            UpdateSelectedReclamations(selectedStatus);
        }

        private void UpdateSelectedReclamations(string status)
        {
            // Force commit any pending edits
            dataGridViewReclamations.EndEdit();

            List<int> selectedIds = new List<int>();

            foreach (DataGridViewRow row in dataGridViewReclamations.Rows)
            {
                // Skip the new row (if any)
                if (row.IsNewRow) continue;

                DataGridViewCell cell = row.Cells["Select"];
                if (cell != null && cell.Value != null)
                {
                    try
                    {
                        if (Convert.ToBoolean(cell.Value))
                        {
                            object idValue = row.Cells["Id"].Value;
                            if (idValue != null && idValue != DBNull.Value)
                            {
                                int id = Convert.ToInt32(idValue);
                                selectedIds.Add(id);
                                Debug.WriteLine($"Selected ID: {id}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error reading row: {ex.Message}");
                    }
                }
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins une réclamation.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Debug.WriteLine($"Updating {selectedIds.Count} reclamation(s) to status: '{status}'");

            bool allSuccess = true;
            int successCount = 0;
            foreach (int id in selectedIds)
            {
                Debug.WriteLine($"Calling UpdateReclamationStatus for ID: {id}, Status: '{status}', UserType: '{_userType}'");
                bool success = _reclamationController.UpdateReclamationStatus(id, status, _userType);
                if (success)
                {
                    successCount++;
                    Debug.WriteLine($"Successfully updated ID: {id}");
                }
                else
                {
                    allSuccess = false;
                    Debug.WriteLine($"Failed to update ID: {id}");
                }
            }

            if (allSuccess)
            {
                MessageBox.Show($"Statut mis à jour avec succès pour {successCount} réclamation(s).", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Refresh the data to show the updated status
                LoadReclamationsByUserType();
            }
            else
            {
                MessageBox.Show($"Mise à jour partielle: {successCount} sur {selectedIds.Count} réclamation(s) mises à jour avec succès.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Refresh the data to show the updated status
                LoadReclamationsByUserType();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            // Force commit any pending edits
            dataGridViewReclamations.EndEdit();

            List<int> selectedIds = new List<int>();

            foreach (DataGridViewRow row in dataGridViewReclamations.Rows)
            {
                // Skip the new row (if any)
                if (row.IsNewRow) continue;

                DataGridViewCell cell = row.Cells["Select"];
                if (cell != null && cell.Value != null && Convert.ToBoolean(cell.Value))
                {
                    object idValue = row.Cells["Id"].Value;
                    if (idValue != null)
                    {
                        selectedIds.Add(Convert.ToInt32(idValue));
                    }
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
                    // Refresh the data to show the remaining reclamations
                    LoadReclamationsByUserType();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression de certaines réclamations.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Refresh the data to show the current state
                    LoadReclamationsByUserType();
                }
            }
        }

        // Event handler to commit checkbox changes when clicked
        private void dataGridViewReclamations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dataGridViewReclamations.Columns[e.ColumnIndex].Name == "Select")
            {
                dataGridViewReclamations.CommitEdit(DataGridViewDataErrorContexts.Commit);
                return;
            }
            if (dataGridViewReclamations.Columns[e.ColumnIndex].Name == "colCommentairesType")
            {
                var row = dataGridViewReclamations.Rows[e.RowIndex];
                if (row.Tag is int reclamationId && reclamationId > 0)
                {
                    int adminId = GetOrCreateAdminUserId();
                    var form = new gestiondereclamation.Forms.CommentaireListForm(reclamationId, adminId);
                    form.Show();
                }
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

        // Event handler to handle when a cell enters edit mode (for checkboxes)
        private void dataGridViewReclamations_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridViewReclamations.CurrentCell is DataGridViewCheckBoxCell)
            {
                dataGridViewReclamations.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Event handler to format the "État" column with colors
        private void dataGridViewReclamations_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewReclamations.Columns[e.ColumnIndex].Name == "Etat" && e.RowIndex >= 0)
            {
                string statusText = e.Value as string;
                if (statusText != null)
                {
                    if (statusText == "En cours")
                    {
                        e.CellStyle.ForeColor = Color.Blue;
                        e.CellStyle.Font = new Font(dataGridViewReclamations.Font, FontStyle.Bold);
                    }
                    else if (statusText == "Refusée")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dataGridViewReclamations.Font, FontStyle.Bold);
                    }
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

        private void dataGridViewReclamations_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // This method is auto-generated and can be left empty
        }
    }
}