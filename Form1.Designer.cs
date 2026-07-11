using System.Drawing;
using System.Windows.Forms;
namespace gestiondereclamation
{
    partial class Form1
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
            this.sidebar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnReclEtud = new System.Windows.Forms.Button();
            this.btnReclEns = new System.Windows.Forms.Button();
            this.btnVotes = new System.Windows.Forms.Button();
            this.btnVisitUs = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTopCards = new System.Windows.Forms.Panel();
            this.cardTotalVotes = new System.Windows.Forms.Panel();
            this.lblVotesValue = new System.Windows.Forms.Label();
            this.lblVotesTitle = new System.Windows.Forms.Label();
            this.cardUnresolved = new System.Windows.Forms.Panel();
            this.lblUnresolvedValue = new System.Windows.Forms.Label();
            this.lblUnresolvedTitle = new System.Windows.Forms.Label();
            this.cardResolved = new System.Windows.Forms.Panel();
            this.lblResolvedValue = new System.Windows.Forms.Label();
            this.lblResolvedTitle = new System.Windows.Forms.Label();
            this.cardTotalRecl = new System.Windows.Forms.Panel();
            this.lblTotalReclValue = new System.Windows.Forms.Label();
            this.lblTotalReclTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.lblOverview = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.pnlInProgress = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRefusee = new System.Windows.Forms.Button();
            this.btnEnCours = new System.Windows.Forms.Button();
            this.btnResolue = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblInProgress = new System.Windows.Forms.Label();
            this.pnlResolved = new System.Windows.Forms.Panel();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.lblResolvedList = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.pnlTopCards.SuspendLayout();
            this.cardTotalVotes.SuspendLayout();
            this.cardUnresolved.SuspendLayout();
            this.cardResolved.SuspendLayout();
            this.cardTotalRecl.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlInProgress.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlResolved.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(28)))), ((int)(((byte)(50)))));
            this.sidebar.Controls.Add(this.lblTitle);
            this.sidebar.Controls.Add(this.btnDashboard);
            this.sidebar.Controls.Add(this.btnReclEtud);
            this.sidebar.Controls.Add(this.btnReclEns);
            this.sidebar.Controls.Add(this.btnVotes);
            this.sidebar.Controls.Add(this.btnVisitUs);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(240, 725);
            this.sidebar.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(184, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ITBS Admin";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(220, 40);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Tableau de bord";
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnReclEtud
            // 
            this.btnReclEtud.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnReclEtud.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReclEtud.ForeColor = System.Drawing.Color.White;
            this.btnReclEtud.Location = new System.Drawing.Point(10, 150);
            this.btnReclEtud.Name = "btnReclEtud";
            this.btnReclEtud.Size = new System.Drawing.Size(220, 40);
            this.btnReclEtud.TabIndex = 2;
            this.btnReclEtud.Text = "Réclamations Étudiants";
            // 
            // btnReclEns
            // 
            this.btnReclEns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReclEns.ForeColor = System.Drawing.Color.White;
            this.btnReclEns.Location = new System.Drawing.Point(10, 200);
            this.btnReclEns.Name = "btnReclEns";
            this.btnReclEns.Size = new System.Drawing.Size(220, 40);
            this.btnReclEns.TabIndex = 3;
            this.btnReclEns.Text = "Réclamations Enseignants";
            // 
            // btnVotes
            // 
            this.btnVotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVotes.ForeColor = System.Drawing.Color.White;
            this.btnVotes.Location = new System.Drawing.Point(10, 250);
            this.btnVotes.Name = "btnVotes";
            this.btnVotes.Size = new System.Drawing.Size(220, 40);
            this.btnVotes.TabIndex = 4;
            this.btnVotes.Text = "Votes";
            // 
            // btnVisitUs
            // 
            this.btnVisitUs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnVisitUs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisitUs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVisitUs.ForeColor = System.Drawing.Color.White;
            this.btnVisitUs.Location = new System.Drawing.Point(10, 600);
            this.btnVisitUs.Name = "btnVisitUs";
            this.btnVisitUs.Size = new System.Drawing.Size(200, 40);
            this.btnVisitUs.TabIndex = 8;
            this.btnVisitUs.Text = "VISIT US";
            this.btnVisitUs.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.IndianRed;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 651);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 40);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Se déconnecter";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // pnlTopCards
            // 
            this.pnlTopCards.Controls.Add(this.cardTotalVotes);
            this.pnlTopCards.Controls.Add(this.cardUnresolved);
            this.pnlTopCards.Controls.Add(this.cardResolved);
            this.pnlTopCards.Controls.Add(this.cardTotalRecl);
            this.pnlTopCards.Controls.Add(this.pnlHeader);
            this.pnlTopCards.Location = new System.Drawing.Point(260, 20);
            this.pnlTopCards.Name = "pnlTopCards";
            this.pnlTopCards.Size = new System.Drawing.Size(1220, 220);
            this.pnlTopCards.TabIndex = 1;
            // 
            // cardTotalVotes
            // 
            this.cardTotalVotes.BackColor = System.Drawing.Color.White;
            this.cardTotalVotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalVotes.Controls.Add(this.lblVotesValue);
            this.cardTotalVotes.Controls.Add(this.lblVotesTitle);
            this.cardTotalVotes.Location = new System.Drawing.Point(790, 110);
            this.cardTotalVotes.Name = "cardTotalVotes";
            this.cardTotalVotes.Size = new System.Drawing.Size(240, 95);
            this.cardTotalVotes.TabIndex = 4;
            // 
            // lblVotesValue
            // 
            this.lblVotesValue.AutoSize = true;
            this.lblVotesValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVotesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblVotesValue.Location = new System.Drawing.Point(80, 40);
            this.lblVotesValue.Name = "lblVotesValue";
            this.lblVotesValue.Size = new System.Drawing.Size(92, 54);
            this.lblVotesValue.TabIndex = 0;
            this.lblVotesValue.Text = "372";
            this.lblVotesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVotesTitle
            // 
            this.lblVotesTitle.AutoSize = true;
            this.lblVotesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVotesTitle.Location = new System.Drawing.Point(20, 10);
            this.lblVotesTitle.Name = "lblVotesTitle";
            this.lblVotesTitle.Size = new System.Drawing.Size(107, 23);
            this.lblVotesTitle.TabIndex = 0;
            this.lblVotesTitle.Text = "Votes Totaux";
            // 
            // cardUnresolved
            // 
            this.cardUnresolved.BackColor = System.Drawing.Color.White;
            this.cardUnresolved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardUnresolved.Controls.Add(this.lblUnresolvedValue);
            this.cardUnresolved.Controls.Add(this.lblUnresolvedTitle);
            this.cardUnresolved.Location = new System.Drawing.Point(530, 110);
            this.cardUnresolved.Name = "cardUnresolved";
            this.cardUnresolved.Size = new System.Drawing.Size(240, 95);
            this.cardUnresolved.TabIndex = 3;
            // 
            // lblUnresolvedValue
            // 
            this.lblUnresolvedValue.AutoSize = true;
            this.lblUnresolvedValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnresolvedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblUnresolvedValue.Location = new System.Drawing.Point(90, 40);
            this.lblUnresolvedValue.Name = "lblUnresolvedValue";
            this.lblUnresolvedValue.Size = new System.Drawing.Size(69, 54);
            this.lblUnresolvedValue.TabIndex = 1;
            this.lblUnresolvedValue.Text = "43";
            this.lblUnresolvedValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUnresolvedTitle
            // 
            this.lblUnresolvedTitle.AutoSize = true;
            this.lblUnresolvedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnresolvedTitle.Location = new System.Drawing.Point(20, 10);
            this.lblUnresolvedTitle.Name = "lblUnresolvedTitle";
            this.lblUnresolvedTitle.Size = new System.Drawing.Size(220, 23);
            this.lblUnresolvedTitle.TabIndex = 0;
            this.lblUnresolvedTitle.Text = "Réclamations Non Résolues";
            // 
            // cardResolved
            // 
            this.cardResolved.BackColor = System.Drawing.Color.White;
            this.cardResolved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardResolved.Controls.Add(this.lblResolvedValue);
            this.cardResolved.Controls.Add(this.lblResolvedTitle);
            this.cardResolved.Location = new System.Drawing.Point(270, 110);
            this.cardResolved.Name = "cardResolved";
            this.cardResolved.Size = new System.Drawing.Size(240, 95);
            this.cardResolved.TabIndex = 2;
            // 
            // lblResolvedValue
            // 
            this.lblResolvedValue.AutoSize = true;
            this.lblResolvedValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResolvedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblResolvedValue.Location = new System.Drawing.Point(90, 40);
            this.lblResolvedValue.Name = "lblResolvedValue";
            this.lblResolvedValue.Size = new System.Drawing.Size(69, 54);
            this.lblResolvedValue.TabIndex = 1;
            this.lblResolvedValue.Text = "85";
            this.lblResolvedValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResolvedTitle
            // 
            this.lblResolvedTitle.AutoSize = true;
            this.lblResolvedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResolvedTitle.Location = new System.Drawing.Point(20, 10);
            this.lblResolvedTitle.Name = "lblResolvedTitle";
            this.lblResolvedTitle.Size = new System.Drawing.Size(178, 23);
            this.lblResolvedTitle.TabIndex = 0;
            this.lblResolvedTitle.Text = "Réclamations résolues";
            // 
            // cardTotalRecl
            // 
            this.cardTotalRecl.BackColor = System.Drawing.Color.White;
            this.cardTotalRecl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalRecl.Controls.Add(this.lblTotalReclValue);
            this.cardTotalRecl.Controls.Add(this.lblTotalReclTitle);
            this.cardTotalRecl.Location = new System.Drawing.Point(10, 110);
            this.cardTotalRecl.Name = "cardTotalRecl";
            this.cardTotalRecl.Size = new System.Drawing.Size(240, 95);
            this.cardTotalRecl.TabIndex = 1;
            // 
            // lblTotalReclValue
            // 
            this.lblTotalReclValue.AutoSize = true;
            this.lblTotalReclValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReclValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblTotalReclValue.Location = new System.Drawing.Point(80, 40);
            this.lblTotalReclValue.Name = "lblTotalReclValue";
            this.lblTotalReclValue.Size = new System.Drawing.Size(92, 54);
            this.lblTotalReclValue.TabIndex = 1;
            this.lblTotalReclValue.Text = "128";
            this.lblTotalReclValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalReclTitle
            // 
            this.lblTotalReclTitle.AutoSize = true;
            this.lblTotalReclTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReclTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTotalReclTitle.Name = "lblTotalReclTitle";
            this.lblTotalReclTitle.Size = new System.Drawing.Size(152, 23);
            this.lblTotalReclTitle.TabIndex = 0;
            this.lblTotalReclTitle.Text = "Total Réclamations";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblStatsTitle);
            this.pnlHeader.Controls.Add(this.lblOverview);
            this.pnlHeader.Controls.Add(this.lblDashboardTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1220, 100);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatsTitle.Location = new System.Drawing.Point(8, 70);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(262, 32);
            this.lblStatsTitle.TabIndex = 2;
            this.lblStatsTitle.Text = "Statistiques générales";
            // 
            // lblOverview
            // 
            this.lblOverview.AutoSize = true;
            this.lblOverview.Location = new System.Drawing.Point(10, 45);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(287, 16);
            this.lblOverview.TabIndex = 1;
            this.lblOverview.Text = "Vue d'ensemble des réclamations et des votes";
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.Location = new System.Drawing.Point(3, 3);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(487, 41);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Tableau de bord - Administration";
            // 
            // pnlInProgress
            // 
            this.pnlInProgress.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlInProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInProgress.Controls.Add(this.pnlButtons);
            this.pnlInProgress.Controls.Add(this.dataGridView1);
            this.pnlInProgress.Controls.Add(this.lblInProgress);
            this.pnlInProgress.Location = new System.Drawing.Point(250, 250);
            this.pnlInProgress.Name = "pnlInProgress";
            this.pnlInProgress.Size = new System.Drawing.Size(680, 460);
            this.pnlInProgress.TabIndex = 5;
            this.pnlInProgress.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInProgress_Paint);
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnValider);
            this.pnlButtons.Controls.Add(this.btnSupprimer);
            this.pnlButtons.Controls.Add(this.btnRefusee);
            this.pnlButtons.Controls.Add(this.btnEnCours);
            this.pnlButtons.Controls.Add(this.btnResolue);
            this.pnlButtons.Location = new System.Drawing.Point(16, 400);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(660, 50);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnValider.ForeColor = System.Drawing.Color.White;
            this.btnValider.Location = new System.Drawing.Point(560, 10);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(100, 30);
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
            this.btnSupprimer.Location = new System.Drawing.Point(430, 10);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(120, 30);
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
            this.btnRefusee.Location = new System.Drawing.Point(300, 10);
            this.btnRefusee.Name = "btnRefusee";
            this.btnRefusee.Size = new System.Drawing.Size(120, 30);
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
            this.btnEnCours.Location = new System.Drawing.Point(160, 10);
            this.btnEnCours.Name = "btnEnCours";
            this.btnEnCours.Size = new System.Drawing.Size(120, 30);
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
            this.btnResolue.Location = new System.Drawing.Point(20, 10);
            this.btnResolue.Name = "btnResolue";
            this.btnResolue.Size = new System.Drawing.Size(120, 30);
            this.btnResolue.TabIndex = 0;
            this.btnResolue.Text = "Résolue";
            this.btnResolue.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 69);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(660, 320);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // lblInProgress
            // 
            this.lblInProgress.AutoSize = true;
            this.lblInProgress.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgress.Location = new System.Drawing.Point(16, 10);
            this.lblInProgress.Name = "lblInProgress";
            this.lblInProgress.Size = new System.Drawing.Size(271, 32);
            this.lblInProgress.TabIndex = 0;
            this.lblInProgress.Text = "Réclamations en cours";
            // 
            // pnlResolved
            // 
            this.pnlResolved.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlResolved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResolved.Controls.Add(this.dataGridView2);
            this.pnlResolved.Controls.Add(this.lblResolvedList);
            this.pnlResolved.Location = new System.Drawing.Point(940, 250);
            this.pnlResolved.Name = "pnlResolved";
            this.pnlResolved.Size = new System.Drawing.Size(640, 460);
            this.pnlResolved.TabIndex = 6;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.GridColor = System.Drawing.SystemColors.HighlightText;
            this.dataGridView2.Location = new System.Drawing.Point(20, 69);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.Size = new System.Drawing.Size(600, 370);
            this.dataGridView2.TabIndex = 4;
            // 
            // lblResolvedList
            // 
            this.lblResolvedList.AutoSize = true;
            this.lblResolvedList.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResolvedList.Location = new System.Drawing.Point(20, 10);
            this.lblResolvedList.Name = "lblResolvedList";
            this.lblResolvedList.Size = new System.Drawing.Size(268, 32);
            this.lblResolvedList.TabIndex = 0;
            this.lblResolvedList.Text = "Réclamations résolues";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1800, 725);
            this.Controls.Add(this.pnlResolved);
            this.Controls.Add(this.pnlInProgress);
            this.Controls.Add(this.pnlTopCards);
            this.Controls.Add(this.sidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "ITBS Admin Dashboard";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.pnlTopCards.ResumeLayout(false);
            this.cardTotalVotes.ResumeLayout(false);
            this.cardTotalVotes.PerformLayout();
            this.cardUnresolved.ResumeLayout(false);
            this.cardUnresolved.PerformLayout();
            this.cardResolved.ResumeLayout(false);
            this.cardResolved.PerformLayout();
            this.cardTotalRecl.ResumeLayout(false);
            this.cardTotalRecl.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlInProgress.ResumeLayout(false);
            this.pnlInProgress.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlResolved.ResumeLayout(false);
            this.pnlResolved.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel sidebar = null;
        private Button btnDashboard = null;
        private Button btnReclEtud = null;
        private Button btnReclEns = null;
        private Button btnVotes = null;
        private Button btnVisitUs = null;
        private Button btnLogout = null;
        private Label lblTitle = null;
        private Panel pnlTopCards = null;
        private Panel pnlHeader = null;
        private Label lblStatsTitle = null;
        private Label lblOverview = null;
        private Label lblDashboardTitle = null;
        private Panel cardTotalRecl = null;
        private Label lblTotalReclValue = null;
        private Label lblTotalReclTitle = null;
        private Panel cardResolved = null;
        private Label lblResolvedValue = null;
        private Label lblResolvedTitle = null;
        private Panel cardUnresolved = null;
        private Label lblUnresolvedValue = null;
        private Label lblUnresolvedTitle = null;
        private Panel cardTotalVotes = null;
        private Label lblVotesValue = null;
        private Label lblVotesTitle = null;
        private Panel pnlInProgress = null;
        private Label lblInProgress = null;
        private DataGridView dataGridView1 = null;
        private Panel pnlResolved = null;
        private Label lblResolvedList = null;
        private DataGridView dataGridView2 = null;
        private Panel pnlButtons = null;
        private Button btnResolue = null;
        private Button btnEnCours = null;
        private Button btnRefusee = null;
        private Button btnSupprimer = null;
        private Button btnValider = null;
    }
}