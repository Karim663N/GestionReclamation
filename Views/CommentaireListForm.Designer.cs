namespace gestiondereclamation.Forms
{
    partial class CommentaireListForm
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
            this.commentsGrid = new System.Windows.Forms.DataGridView();
            this.btnAddComment = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.colPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SuspendLayout();
            // 
            // commentsGrid
            // 
            this.commentsGrid.AllowUserToAddRows = false;
            this.commentsGrid.AllowUserToDeleteRows = false;
            this.commentsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.commentsGrid.BackgroundColor = System.Drawing.Color.White;
            this.commentsGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.commentsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.commentsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPerson,
            this.colComment,
            this.colDate});
            this.commentsGrid.Location = new System.Drawing.Point(12, 52);
            this.commentsGrid.Name = "commentsGrid";
            this.commentsGrid.ReadOnly = true;
            this.commentsGrid.RowHeadersVisible = false;
            this.commentsGrid.RowTemplate.Height = 28;
            this.commentsGrid.Size = new System.Drawing.Size(560, 300);
            this.commentsGrid.TabIndex = 0;
            // 
            // btnAddComment
            // 
            this.btnAddComment.Location = new System.Drawing.Point(12, 12);
            this.btnAddComment.Name = "btnAddComment";
            this.btnAddComment.Size = new System.Drawing.Size(120, 30);
            this.btnAddComment.TabIndex = 1;
            this.btnAddComment.Text = "Ajouter";
            this.btnAddComment.UseVisualStyleBackColor = true;
            this.btnAddComment.Click += new System.EventHandler(this.btnAddComment_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(452, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Fermer";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // colPerson
            // 
            this.colPerson.HeaderText = "Personne";
            this.colPerson.MinimumWidth = 60;
            this.colPerson.Name = "colPerson";
            this.colPerson.ReadOnly = true;
            // 
            // colComment
            // 
            this.colComment.HeaderText = "Commentaire";
            this.colComment.MinimumWidth = 100;
            this.colComment.Name = "colComment";
            this.colComment.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 80;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // CommentaireListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 364);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddComment);
            this.Controls.Add(this.commentsGrid);
            this.Name = "CommentaireListForm";
            this.Text = "Commentaires";
            this.Load += new System.EventHandler(this.CommentaireListForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView commentsGrid;
        private System.Windows.Forms.Button btnAddComment;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    }
}
