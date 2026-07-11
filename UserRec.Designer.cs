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
    partial class UserRec
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Button btnVotes;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftCard;
        private System.Windows.Forms.Panel rightCard;
        private System.Windows.Forms.TableLayoutPanel leftLayout;
        private System.Windows.Forms.Label leftTitleLabel;
        private System.Windows.Forms.Label rightTitleLabel;
        private System.Windows.Forms.Label lblUserType;
        private System.Windows.Forms.ComboBox cboUserType;
        private System.Windows.Forms.Label lblIdentifiant;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label lblObjet;
        private System.Windows.Forms.TextBox txtObjet;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.DataGridView dgvReclamations;
        private System.Windows.Forms.TableLayoutPanel rightLayout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.btnVotes = new System.Windows.Forms.Button();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftTitleLabel = new System.Windows.Forms.Label();
            this.lblUserType = new System.Windows.Forms.Label();
            this.cboUserType = new System.Windows.Forms.ComboBox();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblObjet = new System.Windows.Forms.Label();
            this.txtObjet = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.rightCard = new System.Windows.Forms.Panel();
            this.rightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.rightTitleLabel = new System.Windows.Forms.Label();
            this.dgvReclamations = new System.Windows.Forms.DataGridView();
            this.colIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObjet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEtat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMessages = new System.Windows.Forms.DataGridViewButtonColumn();
            // 
            // colEtat
            // 
            this.colEtat.HeaderText = "État";
            this.colEtat.MinimumWidth = 6;
            this.colEtat.Name = "colEtat";
            this.colEtat.ReadOnly = true;
            this.colEtat.Width = 125;
            this.headerPanel.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftCard.SuspendLayout();
            this.leftLayout.SuspendLayout();
            this.rightCard.SuspendLayout();
            this.rightLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamations)).BeginInit();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.headerPanel.Controls.Add(this.btnVotes);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1400, 110);
            this.headerPanel.TabIndex = 1;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(0, 0);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(879, 50);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Gestion des Réclamations Étudiants / Enseignants";
            // 
            // btnVotes
            // 
            this.btnVotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVotes.BackColor = System.Drawing.Color.White;
            this.btnVotes.FlatAppearance.BorderSize = 0;
            this.btnVotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVotes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnVotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.btnVotes.Location = new System.Drawing.Point(1250, 35);
            this.btnVotes.Name = "btnVotes";
            this.btnVotes.Size = new System.Drawing.Size(120, 40);
            this.btnVotes.TabIndex = 2;
            this.btnVotes.Text = "Votes";
            this.btnVotes.UseVisualStyleBackColor = false;
            this.btnVotes.Click += new System.EventHandler(this.BtnVotes_Click);
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainLayout.Controls.Add(this.leftCard, 0, 0);
            this.mainLayout.Controls.Add(this.rightCard, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 110);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(20);
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(1400, 690);
            this.mainLayout.TabIndex = 0;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leftCard.Controls.Add(this.leftLayout);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(23, 23);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(24);
            this.leftCard.Size = new System.Drawing.Size(674, 644);
            this.leftCard.TabIndex = 0;
            // 
            // leftLayout
            // 
            this.leftLayout.ColumnCount = 1;
            this.leftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.Controls.Add(this.leftTitleLabel, 0, 0);
            this.leftLayout.Controls.Add(this.lblUserType, 0, 1);
            this.leftLayout.Controls.Add(this.cboUserType, 0, 2);
            this.leftLayout.Controls.Add(this.lblIdentifiant, 0, 3);
            this.leftLayout.Controls.Add(this.txtIdentifiant, 0, 4);
            this.leftLayout.Controls.Add(this.lblObjet, 0, 5);
            this.leftLayout.Controls.Add(this.txtObjet, 0, 6);
            this.leftLayout.Controls.Add(this.lblDescription, 0, 7);
            this.leftLayout.Controls.Add(this.txtDescription, 0, 8);
            this.leftLayout.Controls.Add(this.btnAjouter, 0, 9);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftLayout.Location = new System.Drawing.Point(24, 24);
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.RowCount = 10;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.leftLayout.Size = new System.Drawing.Size(626, 596);
            this.leftLayout.TabIndex = 0;
            // 
            // leftTitleLabel
            // 
            this.leftTitleLabel.AutoSize = true;
            this.leftTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leftTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.leftTitleLabel.Location = new System.Drawing.Point(3, 0);
            this.leftTitleLabel.Name = "leftTitleLabel";
            this.leftTitleLabel.Size = new System.Drawing.Size(620, 40);
            this.leftTitleLabel.TabIndex = 0;
            this.leftTitleLabel.Text = "Ajouter / Modifier Réclamation";
            this.leftTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserType
            // 
            this.lblUserType.AutoSize = true;
            this.lblUserType.Location = new System.Drawing.Point(0, 40);
            this.lblUserType.Margin = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.lblUserType.Name = "lblUserType";
            this.lblUserType.Size = new System.Drawing.Size(139, 23);
            this.lblUserType.TabIndex = 1;
            this.lblUserType.Text = "Type d\'utilisateur";
            // 
            // cboUserType
            // 
            this.cboUserType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserType.Items.AddRange(new object[] {
            "Étudiant",
            "Enseignant"});
            this.cboUserType.Location = new System.Drawing.Point(0, 75);
            this.cboUserType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboUserType.Name = "cboUserType";
            this.cboUserType.Size = new System.Drawing.Size(626, 35);
            this.cboUserType.TabIndex = 2;
            // 
            // lblIdentifiant
            // 
            this.lblIdentifiant.AutoSize = true;
            this.lblIdentifiant.Location = new System.Drawing.Point(0, 120);
            this.lblIdentifiant.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblIdentifiant.Name = "lblIdentifiant";
            this.lblIdentifiant.Size = new System.Drawing.Size(150, 23);
            this.lblIdentifiant.TabIndex = 3;
            this.lblIdentifiant.Text = "Matricule Étudiant";
            // 
            // txtIdentifiant
            // 
            this.txtIdentifiant.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIdentifiant.Location = new System.Drawing.Point(0, 155);
            this.txtIdentifiant.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(626, 35);
            this.txtIdentifiant.TabIndex = 4;
            // 
            // lblObjet
            // 
            this.lblObjet.AutoSize = true;
            this.lblObjet.Location = new System.Drawing.Point(0, 200);
            this.lblObjet.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblObjet.Name = "lblObjet";
            this.lblObjet.Size = new System.Drawing.Size(52, 23);
            this.lblObjet.TabIndex = 5;
            this.lblObjet.Text = "Objet";
            // 
            // txtObjet
            // 
            this.txtObjet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtObjet.Location = new System.Drawing.Point(0, 235);
            this.txtObjet.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtObjet.Name = "txtObjet";
            this.txtObjet.Size = new System.Drawing.Size(626, 35);
            this.txtObjet.TabIndex = 6;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(0, 280);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(96, 23);
            this.lblDescription.TabIndex = 7;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.Location = new System.Drawing.Point(0, 315);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(626, 231);
            this.txtDescription.TabIndex = 8;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(230)))), ((int)(((byte)(92)))));
            this.btnAjouter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(0, 556);
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(626, 40);
            this.btnAjouter.TabIndex = 9;
            this.btnAjouter.Text = "Ajouter Réclamation";
            this.btnAjouter.UseVisualStyleBackColor = false;
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rightCard.Controls.Add(this.rightLayout);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(703, 23);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(24);
            this.rightCard.Size = new System.Drawing.Size(674, 644);
            this.rightCard.TabIndex = 1;
            // 
            // rightLayout
            // 
            this.rightLayout.ColumnCount = 1;
            this.rightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.Controls.Add(this.rightTitleLabel, 0, 0);
            this.rightLayout.Controls.Add(this.dgvReclamations, 0, 1);
            this.rightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightLayout.Location = new System.Drawing.Point(24, 24);
            this.rightLayout.Name = "rightLayout";
            this.rightLayout.RowCount = 2;
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.Size = new System.Drawing.Size(626, 596);
            this.rightLayout.TabIndex = 2;
            // 
            // rightTitleLabel
            // 
            this.rightTitleLabel.AutoSize = true;
            this.rightTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rightTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            this.rightTitleLabel.Location = new System.Drawing.Point(0, 0);
            this.rightTitleLabel.Name = "rightTitleLabel";
            this.rightTitleLabel.Size = new System.Drawing.Size(626, 50);
            this.rightTitleLabel.TabIndex = 0;
            this.rightTitleLabel.Text = "Liste des Réclamations";
            this.rightTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvReclamations
            // 
            this.dgvReclamations.AllowUserToAddRows = false;
            this.dgvReclamations.AllowUserToDeleteRows = false;
            this.dgvReclamations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReclamations.BackgroundColor = System.Drawing.Color.White;
            this.dgvReclamations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReclamations.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReclamations.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(197)))), ((int)(((byte)(187)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReclamations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReclamations.ColumnHeadersHeight = 40;
            this.dgvReclamations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIndex,
            this.colType,
            this.colObjet,
            this.colDescription,
            this.colEtat,
            this.colMessages});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReclamations.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReclamations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReclamations.EnableHeadersVisualStyles = false;
            this.dgvReclamations.Location = new System.Drawing.Point(0, 50);
            this.dgvReclamations.Name = "dgvReclamations";
            this.dgvReclamations.ReadOnly = true;
            this.dgvReclamations.RowHeadersWidth = 51;
            this.dgvReclamations.RowTemplate.Height = 40;
            this.dgvReclamations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReclamations.Size = new System.Drawing.Size(626, 546);
            this.dgvReclamations.TabIndex = 1;
            // 
            // colIndex
            // 
            this.colIndex.HeaderText = "#";
            this.colIndex.MinimumWidth = 6;
            this.colIndex.Name = "colIndex";
            this.colIndex.ReadOnly = true;
            this.colIndex.Width = 50;
            // 
            // colType
            // 
            this.colType.HeaderText = "Type";
            this.colType.MinimumWidth = 6;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Width = 90;
            // 
            // colMessages
            // 
            this.colMessages.HeaderText = "Commentaires";
            this.colMessages.MinimumWidth = 6;
            this.colMessages.Name = "colMessages";
            this.colMessages.ReadOnly = true;
            this.colMessages.Text = "Commentaires";
            this.colMessages.UseColumnTextForButtonValue = true;
            // 
            // colObjet
            // 
            this.colObjet.HeaderText = "Objet";
            this.colObjet.MinimumWidth = 6;
            this.colObjet.Name = "colObjet";
            this.colObjet.ReadOnly = true;
            this.colObjet.Width = 140;
            // 
            // colDescription
            // 
            this.colDescription.HeaderText = "Description";
            this.colDescription.MinimumWidth = 6;
            this.colDescription.Name = "colDescription";
            this.colDescription.ReadOnly = true;
            this.colDescription.Width = 220;

            // colEtat
            // 
            this.colEtat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEtat.HeaderText = "État";
            this.colEtat.MinimumWidth = 6;
            this.colEtat.Name = "colEtat";
            this.colEtat.ReadOnly = true;
            this.colEtat.Width = 90;
            // 
            // UserRec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UserRec";
            this.Text = "Gestion des Réclamations";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainLayout.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            this.leftLayout.PerformLayout();
            this.rightCard.ResumeLayout(false);
            this.rightLayout.ResumeLayout(false);
            this.rightLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamations)).EndInit();
            this.ResumeLayout(false);

        }
        private DataGridViewTextBoxColumn colIndex;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colObjet;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colEtat;
        private System.Windows.Forms.DataGridViewButtonColumn colMessages;
    }
}
