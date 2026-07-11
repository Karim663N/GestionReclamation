using System.Drawing;
using System.Windows.Forms;

namespace gestiondereclamation
{
    partial class Home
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
            this.topPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.topServicesPanel = new System.Windows.Forms.Panel();
            this.evenementsPanel = new System.Windows.Forms.Panel();
            this.evenementsDesc = new System.Windows.Forms.Label();
            this.evenementsTitle = new System.Windows.Forms.Label();
            this.soutienPanel = new System.Windows.Forms.Panel();
            this.soutienDesc = new System.Windows.Forms.Label();
            this.soutienTitle = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.btnVisitUs = new System.Windows.Forms.Button();
            this.bottomNavigationPanel = new System.Windows.Forms.Panel();
            this.copyrightLabel = new System.Windows.Forms.Label();
            this.topPanel.SuspendLayout();
            this.topServicesPanel.SuspendLayout();
            this.evenementsPanel.SuspendLayout();
            this.soutienPanel.SuspendLayout();
            this.bottomNavigationPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Margin = new System.Windows.Forms.Padding(4);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1067, 74);
            this.topPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(16, 18);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(334, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Faculté ITBS Nabeul, Tunisia";
            // 
            // topServicesPanel
            // 
            this.topServicesPanel.BackColor = System.Drawing.Color.White;
            this.topServicesPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.topServicesPanel.Controls.Add(this.evenementsPanel);
            this.topServicesPanel.Controls.Add(this.soutienPanel);
            this.topServicesPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topServicesPanel.Location = new System.Drawing.Point(0, 74);
            this.topServicesPanel.Margin = new System.Windows.Forms.Padding(4);
            this.topServicesPanel.Name = "topServicesPanel";
            this.topServicesPanel.Size = new System.Drawing.Size(1067, 200);
            this.topServicesPanel.TabIndex = 1;
            // 
            // evenementsPanel
            // 
            this.evenementsPanel.BackColor = System.Drawing.Color.LightSteelBlue;
            this.evenementsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.evenementsPanel.Controls.Add(this.evenementsDesc);
            this.evenementsPanel.Controls.Add(this.evenementsTitle);
            this.evenementsPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.evenementsPanel.Location = new System.Drawing.Point(580, 12);
            this.evenementsPanel.Margin = new System.Windows.Forms.Padding(4);
            this.evenementsPanel.Name = "evenementsPanel";
            this.evenementsPanel.Size = new System.Drawing.Size(319, 152);
            this.evenementsPanel.TabIndex = 2;
            this.evenementsPanel.Tag = "Événements Académiques";
            // 
            // evenementsDesc
            // 
            this.evenementsDesc.AutoSize = true;
            this.evenementsDesc.Location = new System.Drawing.Point(110, 80);
            this.evenementsDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.evenementsDesc.Name = "evenementsDesc";
            this.evenementsDesc.Size = new System.Drawing.Size(95, 16);
            this.evenementsDesc.TabIndex = 1;
            this.evenementsDesc.Text = "Espace Admin";
            // 
            // evenementsTitle
            // 
            this.evenementsTitle.AutoSize = true;
            this.evenementsTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.evenementsTitle.Location = new System.Drawing.Point(110, 40);
            this.evenementsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.evenementsTitle.Name = "evenementsTitle";
            this.evenementsTitle.Size = new System.Drawing.Size(102, 37);
            this.evenementsTitle.TabIndex = 0;
            this.evenementsTitle.Text = "Admin";
            // 
            // soutienPanel
            // 
            this.soutienPanel.BackColor = System.Drawing.Color.LightSteelBlue;
            this.soutienPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.soutienPanel.Controls.Add(this.soutienDesc);
            this.soutienPanel.Controls.Add(this.soutienTitle);
            this.soutienPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.soutienPanel.Location = new System.Drawing.Point(149, 12);
            this.soutienPanel.Margin = new System.Windows.Forms.Padding(4);
            this.soutienPanel.Name = "soutienPanel";
            this.soutienPanel.Size = new System.Drawing.Size(319, 152);
            this.soutienPanel.TabIndex = 0;
            this.soutienPanel.Tag = "Soutien Étudiant";
            // 
            // soutienDesc
            // 
            this.soutienDesc.AutoSize = true;
            this.soutienDesc.Location = new System.Drawing.Point(91, 80);
            this.soutienDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.soutienDesc.Name = "soutienDesc";
            this.soutienDesc.Size = new System.Drawing.Size(135, 16);
            this.soutienDesc.TabIndex = 1;
            this.soutienDesc.Text = "Signaler un problème";
            // 
            // soutienTitle
            // 
            this.soutienTitle.AutoSize = true;
            this.soutienTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.soutienTitle.Location = new System.Drawing.Point(64, 40);
            this.soutienTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.soutienTitle.Name = "soutienTitle";
            this.soutienTitle.Size = new System.Drawing.Size(189, 37);
            this.soutienTitle.TabIndex = 0;
            this.soutienTitle.Text = "Reclamations";
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.White;
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 274);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(4);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1067, 403);
            this.contentPanel.TabIndex = 2;
            this.contentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.contentPanel_Paint);
            // 
            // btnVisitUs
            // 
            this.btnVisitUs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnVisitUs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVisitUs.FlatAppearance.BorderSize = 0;
            this.btnVisitUs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisitUs.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnVisitUs.ForeColor = System.Drawing.Color.White;
            this.btnVisitUs.Location = new System.Drawing.Point(0, 0);
            this.btnVisitUs.Margin = new System.Windows.Forms.Padding(20);
            this.btnVisitUs.Name = "btnVisitUs";
            this.btnVisitUs.Size = new System.Drawing.Size(1027, 404);
            this.btnVisitUs.TabIndex = 0;
            this.btnVisitUs.Text = "VISIT US";
            this.btnVisitUs.UseVisualStyleBackColor = false;
            // 
            // bottomNavigationPanel
            // 
            this.bottomNavigationPanel.BackColor = System.Drawing.Color.MidnightBlue;
            this.bottomNavigationPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bottomNavigationPanel.Controls.Add(this.copyrightLabel);
            this.bottomNavigationPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomNavigationPanel.Location = new System.Drawing.Point(0, 629);
            this.bottomNavigationPanel.Margin = new System.Windows.Forms.Padding(4);
            this.bottomNavigationPanel.Name = "bottomNavigationPanel";
            this.bottomNavigationPanel.Size = new System.Drawing.Size(1067, 48);
            this.bottomNavigationPanel.TabIndex = 3;
            // 
            // copyrightLabel
            // 
            this.copyrightLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.copyrightLabel.AutoSize = true;
            this.copyrightLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.copyrightLabel.Location = new System.Drawing.Point(399, 17);
            this.copyrightLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.copyrightLabel.Name = "copyrightLabel";
            this.copyrightLabel.Size = new System.Drawing.Size(258, 16);
            this.copyrightLabel.TabIndex = 4;
            this.copyrightLabel.Text = "© 2025 ITBS Nabeul. Tous droits réservés.";
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1067, 677);
            this.Controls.Add(this.bottomNavigationPanel);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topServicesPanel);
            this.Controls.Add(this.topPanel);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1082, 714);
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Faculté ITBS Nabeul";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.topServicesPanel.ResumeLayout(false);
            this.evenementsPanel.ResumeLayout(false);
            this.evenementsPanel.PerformLayout();
            this.soutienPanel.ResumeLayout(false);
            this.soutienPanel.PerformLayout();
            this.bottomNavigationPanel.ResumeLayout(false);
            this.bottomNavigationPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel topServicesPanel;
        private System.Windows.Forms.Panel soutienPanel;
        private System.Windows.Forms.Label soutienTitle;
        private System.Windows.Forms.Label soutienDesc;
        private System.Windows.Forms.Panel evenementsPanel;
        private System.Windows.Forms.Label evenementsTitle;
        private System.Windows.Forms.Label evenementsDesc;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Button btnVisitUs;
        private System.Windows.Forms.Panel bottomNavigationPanel;
        private System.Windows.Forms.Label copyrightLabel;
    }
}