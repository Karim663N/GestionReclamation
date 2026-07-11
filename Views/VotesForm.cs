using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using gestiondereclamation.Controllers;

namespace gestiondereclamation
{
    public partial class VotesForm : Form
    {
        private VoteController _voteController;

        public VotesForm()
        {
            InitializeComponent();
            _voteController = new VoteController();
        }

        private void VotesForm_Load(object sender, EventArgs e)
        {
            LoadVotesData();
        }

        private void LoadVotesData()
        {
            try
            {
                // Get all votes from the database
                var votes = _voteController.GetAllVotes();

                // Create a DataTable to bind to the DataGridView
                DataTable dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("Proposition", typeof(string));
                dt.Columns.Add("Yes", typeof(int));
                dt.Columns.Add("No", typeof(int));

                foreach (var vote in votes)
                {
                    dt.Rows.Add(vote.Id, vote.Proposition, vote.Yes, vote.No);
                }

                dt.DefaultView.Sort = "Id DESC";
                dataGridView1.DataSource = dt.DefaultView;

                // Adjust column widths and headers
                dataGridView1.Columns["Id"].Visible = false; // Hide ID column
                dataGridView1.Columns["Proposition"].HeaderText = "Proposition";
                dataGridView1.Columns["Proposition"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridView1.Columns["Yes"].HeaderText = "Oui";
                dataGridView1.Columns["Yes"].Width = 100;
                dataGridView1.Columns["No"].HeaderText = "Non";
                dataGridView1.Columns["No"].Width = 100;

                // Style the DataGridView
                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 28, 50);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                dataGridView1.RowTemplate.Height = 30;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading votes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Reload()
        {
            LoadVotesData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
