using System;
using System.Drawing;
using System.Windows.Forms;
using gestiondereclamation.Controllers;
using gestiondereclamation.Models;

namespace gestiondereclamation
{
    public partial class UserVote : Form
    {
        public event Action<Vote> VoteAdded;
        private int currentUserId;
        private string currentUserType;
        private RadioButton rbA;
        private RadioButton rbB;
        private RadioButton rbC;
        private TextBox txtComment;
        private Button btnVote;
        private VoteController _voteController;

        public UserVote(int userId, string userType)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserType = userType;
            _voteController = new VoteController();
            this.Load += UserVote_Load;
        }

        private void UserVote_Load(object sender, EventArgs e)
        {
            if (txtComment != null)
            {
                SetPlaceholder(txtComment, "Votre avis...");
            }
        }

        private void btnVote_Click(object sender, EventArgs e)
        {
            string selectedCandidate = "";
            if (rbA != null && rbA.Checked) selectedCandidate = rbA.Text;
            else if (rbB != null && rbB.Checked) selectedCandidate = rbB.Text;
            else if (rbC != null && rbC.Checked) selectedCandidate = rbC.Text;

            string comment = "";
            if (txtComment != null)
            {
                comment = IsPlaceholder(txtComment) ? "" : txtComment.Text;
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                MessageBox.Show("Veuillez saisir un commentaire.", "Commentaire requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var vote = new Vote
            {
                Candidate = selectedCandidate,
                Proposition = comment,
                Yes = 1,
                No = 0
            };

            bool success = _voteController.AddVote(vote);

            if (success)
            {
                try
                {
                    VoteAdded?.Invoke(vote);
                    foreach (Form f in Application.OpenForms)
                    {
                        if (f is gestiondereclamation.VoteList vl)
                        {
                            var mi = typeof(gestiondereclamation.VoteList).GetMethod("LoadVotes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            mi?.Invoke(vl, null);
                        }
                        else if (f is gestiondereclamation.VotesForm vf)
                        {
                            var mi = typeof(gestiondereclamation.VotesForm).GetMethod("Reload", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                            mi?.Invoke(vf, null);
                        }
                    }
                }
                catch { }
                MessageBox.Show($"Votre vote pour {selectedCandidate} a été enregistré avec succès!\n\nCommentaire: {comment}",
                    "Vote Enregistré", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Une erreur s'est produite lors de l'enregistrement de votre vote. Veuillez réessayer.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void titleLabel_Click(object sender, EventArgs e)
        {
        }

        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.ForeColor = Color.Gray;
            tb.Text = placeholder;
            tb.GotFocus += (s, e) =>
            {
                var t = (TextBox)s;
                var ph = t.Tag as string ?? "";
                if (t.Text == ph && t.ForeColor == Color.Gray)
                {
                    t.Text = string.Empty;
                    t.ForeColor = Color.Black;
                }
            };
            tb.LostFocus += (s, e) =>
            {
                var t = (TextBox)s;
                var ph = t.Tag as string ?? "";
                if (string.IsNullOrWhiteSpace(t.Text))
                {
                    t.Text = ph;
                    t.ForeColor = Color.Gray;
                }
            };
        }

        private bool IsPlaceholder(TextBox tb)
        {
            var ph = tb.Tag as string ?? "";
            return tb.Text == ph && tb.ForeColor == Color.Gray;
        }

        private void txtComment_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
