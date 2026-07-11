using System.Windows.Forms;
using System.Drawing;

namespace gestiondereclamation
{
    partial class UserVote
    {
        private System.ComponentModel.IContainer components = null;
        private Panel mainPanel;
        private Label titleLabel;
        private TableLayoutPanel contentLayout;
        private Label instructionLabel;
        private Label commentLabel;

        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.instructionLabel = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.commentLabel = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnVote = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.contentLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.contentLayout);
            this.mainPanel.Controls.Add(this.titleLabel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(900, 500);
            this.mainPanel.TabIndex = 0;
            // 
            // contentLayout
            // 
            this.contentLayout.ColumnCount = 1;
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 852F));
            this.contentLayout.Controls.Add(this.instructionLabel, 0, 0);
            this.contentLayout.Controls.Add(this.rbA, 0, 1);
            this.contentLayout.Controls.Add(this.rbB, 0, 2);
            this.contentLayout.Controls.Add(this.rbC, 0, 3);
            this.contentLayout.Controls.Add(this.commentLabel, 0, 4);
            this.contentLayout.Controls.Add(this.txtComment, 0, 5);
            this.contentLayout.Controls.Add(this.btnVote, 0, 6);
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.Location = new System.Drawing.Point(0, 80);
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.Padding = new System.Windows.Forms.Padding(24);
            this.contentLayout.RowCount = 7;
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.contentLayout.Size = new System.Drawing.Size(900, 420);
            this.contentLayout.TabIndex = 0;
            // 
            // instructionLabel
            // 
            this.instructionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.instructionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.instructionLabel.Location = new System.Drawing.Point(27, 24);
            this.instructionLabel.Name = "instructionLabel";
            this.instructionLabel.Size = new System.Drawing.Size(846, 30);
            this.instructionLabel.TabIndex = 0;
            this.instructionLabel.Text = "Choisissez un candidat :";
            // 
            // rbA
            // 
            this.rbA.AutoSize = true;
            this.rbA.Checked = true;
            this.rbA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbA.Location = new System.Drawing.Point(27, 57);
            this.rbA.Name = "rbA";
            this.rbA.Size = new System.Drawing.Size(125, 24);
            this.rbA.TabIndex = 1;
            this.rbA.TabStop = true;
            this.rbA.Text = "Candidate A";
            // 
            // rbB
            // 
            this.rbB.AutoSize = true;
            this.rbB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbB.Location = new System.Drawing.Point(27, 87);
            this.rbB.Name = "rbB";
            this.rbB.Size = new System.Drawing.Size(124, 24);
            this.rbB.TabIndex = 2;
            this.rbB.Text = "Candidate B";
            // 
            // rbC
            // 
            this.rbC.AutoSize = true;
            this.rbC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbC.Location = new System.Drawing.Point(27, 117);
            this.rbC.Name = "rbC";
            this.rbC.Size = new System.Drawing.Size(125, 24);
            this.rbC.TabIndex = 3;
            this.rbC.Text = "Candidate C";
            // 
            // commentLabel
            // 
            this.commentLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.commentLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.commentLabel.Location = new System.Drawing.Point(27, 144);
            this.commentLabel.Name = "commentLabel";
            this.commentLabel.Size = new System.Drawing.Size(846, 30);
            this.commentLabel.TabIndex = 4;
            this.commentLabel.Text = "Commentaire :";
            // 
            // txtComment
            // 
            this.txtComment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtComment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtComment.Location = new System.Drawing.Point(27, 177);
            this.txtComment.Multiline = true;
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(846, 114);
            this.txtComment.TabIndex = 5;
            this.txtComment.TextChanged += new System.EventHandler(this.txtComment_TextChanged);
            // 
            // btnVote
            // 
            this.btnVote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnVote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVote.FlatAppearance.BorderSize = 0;
            this.btnVote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVote.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnVote.ForeColor = System.Drawing.Color.White;
            this.btnVote.Location = new System.Drawing.Point(27, 297);
            this.btnVote.Name = "btnVote";
            this.btnVote.Size = new System.Drawing.Size(846, 96);
            this.btnVote.TabIndex = 6;
            this.btnVote.Text = "Voter";
            this.btnVote.UseVisualStyleBackColor = false;
            this.btnVote.Click += new System.EventHandler(this.btnVote_Click);
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(900, 80);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Vote Étudiant";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleLabel.Click += new System.EventHandler(this.titleLabel_Click);
            // 
            // UserVote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.mainPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserVote";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vote Étudiant";
            this.mainPanel.ResumeLayout(false);
            this.contentLayout.ResumeLayout(false);
            this.contentLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
