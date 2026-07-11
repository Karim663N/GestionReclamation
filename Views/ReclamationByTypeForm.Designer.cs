using System;
using System.Drawing;
using System.Windows.Forms;

namespace gestiondereclamation
{
    partial class ReclamationsByTypeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridViewReclamations = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRefusee = new System.Windows.Forms.Button();
            this.btnEnCours = new System.Windows.Forms.Button();
            this.btnResolue = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReclamations)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(308, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Réclamations par Type";
            // 
            // dataGridViewReclamations
            // 
            this.dataGridViewReclamations.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewReclamations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReclamations.Location = new System.Drawing.Point(20, 56);
            this.dataGridViewReclamations.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewReclamations.Name = "dataGridViewReclamations";
            this.dataGridViewReclamations.RowHeadersVisible = false;
            this.dataGridViewReclamations.RowHeadersWidth = 51;
            this.dataGridViewReclamations.Size = new System.Drawing.Size(920, 304);
            this.dataGridViewReclamations.TabIndex = 1;
            this.dataGridViewReclamations.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewReclamations_CellContentClick_1);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCount.Location = new System.Drawing.Point(20, 368);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(176, 23);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "Total: 0 réclamation(s)";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(820, 416);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 24);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Actualiser";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(900, 416);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 24);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Fermer";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnValider);
            this.pnlButtons.Controls.Add(this.btnSupprimer);
            this.pnlButtons.Controls.Add(this.btnRefusee);
            this.pnlButtons.Controls.Add(this.btnEnCours);
            this.pnlButtons.Controls.Add(this.btnResolue);
            this.pnlButtons.Location = new System.Drawing.Point(20, 320);
            this.pnlButtons.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(920, 40);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnValider.ForeColor = System.Drawing.Color.White;
            this.btnValider.Location = new System.Drawing.Point(800, 8);
            this.btnValider.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(120, 27);
            this.btnValider.TabIndex = 3;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = false;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.White;
            this.btnSupprimer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.ForeColor = System.Drawing.Color.Black;
            this.btnSupprimer.Location = new System.Drawing.Point(430, 8);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(130, 27);
            this.btnSupprimer.TabIndex = 4;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            // 
            // btnRefusee
            // 
            this.btnRefusee.BackColor = System.Drawing.Color.White;
            this.btnRefusee.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnRefusee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefusee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefusee.ForeColor = System.Drawing.Color.Black;
            this.btnRefusee.Location = new System.Drawing.Point(300, 8);
            this.btnRefusee.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefusee.Name = "btnRefusee";
            this.btnRefusee.Size = new System.Drawing.Size(130, 27);
            this.btnRefusee.TabIndex = 2;
            this.btnRefusee.Text = "Refusée";
            this.btnRefusee.UseVisualStyleBackColor = false;
            // 
            // btnEnCours
            // 
            this.btnEnCours.BackColor = System.Drawing.Color.White;
            this.btnEnCours.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnEnCours.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnCours.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnCours.ForeColor = System.Drawing.Color.Black;
            this.btnEnCours.Location = new System.Drawing.Point(160, 8);
            this.btnEnCours.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEnCours.Name = "btnEnCours";
            this.btnEnCours.Size = new System.Drawing.Size(130, 27);
            this.btnEnCours.TabIndex = 1;
            this.btnEnCours.Text = "En cours";
            this.btnEnCours.UseVisualStyleBackColor = false;
            // 
            // btnResolue
            // 
            this.btnResolue.BackColor = System.Drawing.Color.White;
            this.btnResolue.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnResolue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResolue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnResolue.ForeColor = System.Drawing.Color.Black;
            this.btnResolue.Location = new System.Drawing.Point(20, 8);
            this.btnResolue.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnResolue.Name = "btnResolue";
            this.btnResolue.Size = new System.Drawing.Size(130, 27);
            this.btnResolue.TabIndex = 0;
            this.btnResolue.Text = "Résolue";
            this.btnResolue.UseVisualStyleBackColor = false;
            // 
            // ReclamationsByTypeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 480);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dataGridViewReclamations);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReclamationsByTypeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Réclamations par Type";
            this.Load += new System.EventHandler(this.ReclamationsByTypeForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReclamations)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTitle;
        private DataGridView dataGridViewReclamations;
        private Label lblCount;
        private Button btnRefresh;
        private Button btnClose;
        private Panel pnlButtons;
        private Button btnResolue;
        private Button btnEnCours;
        private Button btnRefusee;
        private Button btnSupprimer;
        private Button btnValider;
    }
}
