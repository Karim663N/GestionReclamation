using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestiondereclamation
{
    public partial class VoteList : Form
    {
        private Controllers.VoteController _controller;
        private int _currentUserId;
        private string _currentUserType;

        public VoteList()
        {
            InitializeComponent();
            _controller = new Controllers.VoteController();
            this.Load += VoteList_Load;
        }

        public VoteList(int userId, string userType) : this()
        {
            _currentUserId = userId;
            _currentUserType = userType;
        }

        private void VoteList_Load(object sender, EventArgs e)
        {
            LoadVotes();
        }

        private void LoadVotes()
        {
            var votes = _controller.GetAllVotes();
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Candidate", typeof(string));
            dt.Columns.Add("Proposition", typeof(string));
            dt.Columns.Add("Yes", typeof(int));
            dt.Columns.Add("No", typeof(int));
            foreach (var v in votes)
            {
                dt.Rows.Add(v.Id, v.Candidate, v.Proposition, v.Yes, v.No);
            }
            var grid = this.Controls.Find("dataGridView1", true);
            if (grid.Length > 0 && grid[0] is DataGridView dgv)
            {
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            }
        }

        public void Reload()
        {
            LoadVotes();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0) return;
            var idObj = dgv.Rows[e.RowIndex].Cells["Id"].Value;
            if (idObj == null) return;
            int id = Convert.ToInt32(idObj);

            var col = dgv.Columns[e.ColumnIndex];
            if (col.Name == "colYesButton")
            {
                int uid = _currentUserId != 0 ? _currentUserId : 1;
                bool ok = _controller.UpdateVoteCountsForUser(id, uid, true);
                if (!ok)
                {
                    MessageBox.Show("Vous avez déjà voté pour cet élément.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadVotes();
            }
            else if (col.Name == "colNoButton")
            {
                int uid = _currentUserId != 0 ? _currentUserId : 1;
                bool ok = _controller.UpdateVoteCountsForUser(id, uid, false);
                if (!ok)
                {
                    MessageBox.Show("Vous avez déjà voté pour cet élément.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadVotes();
            }
        }

        private void BtnAddVote_Click(object sender, EventArgs e)
        {
            int uid = _currentUserId != 0 ? _currentUserId : 1;
            string utype = !string.IsNullOrWhiteSpace(_currentUserType) ? _currentUserType : "etudiant";
            var voteForm = new UserVote(uid, utype);
            voteForm.VoteAdded += v => { LoadVotes(); };
            voteForm.FormClosed += (s, args) => LoadVotes();
            voteForm.Show();
        }
    }
}
