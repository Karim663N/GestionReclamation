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
    partial class VoteList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Button btnAddVote;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.btnAddVote = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.headerPanel.Controls.Add(this.btnAddVote);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(800, 75);
            this.headerPanel.TabIndex = 1;
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(16, 20);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(214, 32);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Liste des Votes";
            // 
            // btnAddVote
            // 
            this.btnAddVote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddVote.BackColor = System.Drawing.Color.White;
            this.btnAddVote.FlatAppearance.BorderSize = 0;
            this.btnAddVote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddVote.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddVote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.btnAddVote.Location = new System.Drawing.Point(650, 20);
            this.btnAddVote.Name = "btnAddVote";
            this.btnAddVote.Size = new System.Drawing.Size(134, 36);
            this.btnAddVote.TabIndex = 2;
            this.btnAddVote.Text = "Ajouter";
            this.btnAddVote.UseVisualStyleBackColor = false;
            this.btnAddVote.Click += new System.EventHandler(this.BtnAddVote_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(18, 28, 50);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // columns
            // 
            var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "Id";
            colId.Visible = false;

            var colCandidate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCandidate.DataPropertyName = "Candidate";
            colCandidate.HeaderText = "Candidat";
            colCandidate.Name = "Candidate";

            var colProp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProp.DataPropertyName = "Proposition";
            colProp.HeaderText = "Proposition";
            colProp.Name = "Proposition";
            colProp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colProp.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;

            var colYes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colYes.DataPropertyName = "Yes";
            colYes.HeaderText = "Oui";
            colYes.Name = "Yes";
            colYes.Width = 80;

            var colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNo.DataPropertyName = "No";
            colNo.HeaderText = "Non";
            colNo.Name = "No";
            colNo.Width = 80;

            var colYesBtn = new System.Windows.Forms.DataGridViewButtonColumn();
            colYesBtn.HeaderText = "";
            colYesBtn.Name = "colYesButton";
            colYesBtn.Text = "Oui";
            colYesBtn.UseColumnTextForButtonValue = true;
            colYesBtn.Width = 80;

            var colNoBtn = new System.Windows.Forms.DataGridViewButtonColumn();
            colNoBtn.HeaderText = "";
            colNoBtn.Name = "colNoButton";
            colNoBtn.Text = "Non";
            colNoBtn.UseColumnTextForButtonValue = true;
            colNoBtn.Width = 80;

            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colCandidate, colProp, colYes, colNo, colYesBtn, colNoBtn });

            // 
            // VoteList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.headerPanel);
            this.Name = "VoteList";
            this.Text = "Liste des Votes";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
