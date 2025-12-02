namespace NICProductionIS.Views
{
    partial class NicListFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.TitleLbl = new System.Windows.Forms.Label();
            this.DataGridView = new System.Windows.Forms.DataGridView();
            this.SearchTxtBox = new System.Windows.Forms.TextBox();
            this.NewBtn = new System.Windows.Forms.Button();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.IdDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NamdDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SurnameDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HeightDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfessionDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BornDateDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BornPlaceDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GenderDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FatherNameDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MotherNameDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IssueDateDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExpiredDateDgvTxtBoxCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PictureDgvImgCol = new System.Windows.Forms.DataGridViewImageColumn();
            this.SearchTxtBox = new System.Windows.Forms.TextBox();
            this.NewBtn = new System.Windows.Forms.Button();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.RefreshBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLbl.Location = new System.Drawing.Point(380, 52);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(723, 46);
            this.TitleLbl.TabIndex = 0;
            this.TitleLbl.Text = "Liste des cartes nationnales d\'identité";
            // 
            // DataGridView
            // 
            this.DataGridView.AllowUserToDeleteRows = false;
            this.DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdDgvTxtBoxCol,
            this.NamdDgvTxtBoxCol,
            this.SurnameDgvTxtBoxCol,
            this.HeightDgvTxtBoxCol,
            this.ProfessionDgvTxtBoxCol,
            this.BornDateDgvTxtBoxCol,
            this.BornPlaceDgvTxtBoxCol,
            this.GenderDgvTxtBoxCol,
            this.FatherNameDgvTxtBoxCol,
            this.MotherNameDgvTxtBoxCol,
            this.IssueDateDgvTxtBoxCol,
            this.ExpiredDateDgvTxtBoxCol,
            this.PictureDgvImgCol});
            this.DataGridView.Location = new System.Drawing.Point(31, 265);
            this.DataGridView.MultiSelect = false;
            this.DataGridView.Name = "DataGridView";
            this.DataGridView.ReadOnly = true;
            this.DataGridView.RowHeadersWidth = 51;
            this.DataGridView.RowTemplate.Height = 24;
            this.DataGridView.Size = new System.Drawing.Size(1552, 465);
            this.DataGridView.TabIndex = 1;
            // 
            // SearchTxtBox
            // 
            this.SearchTxtBox.Location = new System.Drawing.Point(31, 221);
            this.SearchTxtBox.Name = "SearchTxtBox";
            this.SearchTxtBox.Size = new System.Drawing.Size(618, 22);
            this.SearchTxtBox.TabIndex = 1;
            // 
            // NewBtn
            // 
            this.NewBtn.Location = new System.Drawing.Point(712, 221);
            this.NewBtn.Name = "NewBtn";
            this.NewBtn.Size = new System.Drawing.Size(251, 23);
            this.NewBtn.TabIndex = 2;
            this.NewBtn.Text = "Nouveau";
            this.NewBtn.UseVisualStyleBackColor = true;
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.Location = new System.Drawing.Point(1030, 221);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(251, 23);
            this.UpdateBtn.TabIndex = 3;
            this.UpdateBtn.Text = "Modifier";
            this.UpdateBtn.UseVisualStyleBackColor = true;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(1332, 220);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(251, 23);
            this.DeleteBtn.TabIndex = 4;
            this.DeleteBtn.Text = "Supprimer";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            // 
            // IdDgvTxtBoxCol
            // 
            this.IdDgvTxtBoxCol.HeaderText = "Id";
            this.IdDgvTxtBoxCol.MinimumWidth = 6;
            this.IdDgvTxtBoxCol.Name = "IdDgvTxtBoxCol";
            this.IdDgvTxtBoxCol.ReadOnly = true;
            this.IdDgvTxtBoxCol.Visible = false;
            this.IdDgvTxtBoxCol.Width = 125;
            // 
            // NamdDgvTxtBoxCol
            // 
            this.NamdDgvTxtBoxCol.HeaderText = "Nom";
            this.NamdDgvTxtBoxCol.MinimumWidth = 6;
            this.NamdDgvTxtBoxCol.Name = "NamdDgvTxtBoxCol";
            this.NamdDgvTxtBoxCol.ReadOnly = true;
            this.NamdDgvTxtBoxCol.Width = 125;
            // 
            // SurnameDgvTxtBoxCol
            // 
            this.SurnameDgvTxtBoxCol.HeaderText = "Prenom";
            this.SurnameDgvTxtBoxCol.MinimumWidth = 6;
            this.SurnameDgvTxtBoxCol.Name = "SurnameDgvTxtBoxCol";
            this.SurnameDgvTxtBoxCol.ReadOnly = true;
            this.SurnameDgvTxtBoxCol.Width = 125;
            // 
            // HeightDgvTxtBoxCol
            // 
            this.HeightDgvTxtBoxCol.HeaderText = "Taille";
            this.HeightDgvTxtBoxCol.MinimumWidth = 6;
            this.HeightDgvTxtBoxCol.Name = "HeightDgvTxtBoxCol";
            this.HeightDgvTxtBoxCol.ReadOnly = true;
            this.HeightDgvTxtBoxCol.Width = 125;
            // 
            // ProfessionDgvTxtBoxCol
            // 
            this.ProfessionDgvTxtBoxCol.HeaderText = "Profession";
            this.ProfessionDgvTxtBoxCol.MinimumWidth = 6;
            this.ProfessionDgvTxtBoxCol.Name = "ProfessionDgvTxtBoxCol";
            this.ProfessionDgvTxtBoxCol.ReadOnly = true;
            this.ProfessionDgvTxtBoxCol.Width = 125;
            // 
            // BornDateDgvTxtBoxCol
            // 
            this.BornDateDgvTxtBoxCol.HeaderText = "Date de naissance";
            this.BornDateDgvTxtBoxCol.MinimumWidth = 6;
            this.BornDateDgvTxtBoxCol.Name = "BornDateDgvTxtBoxCol";
            this.BornDateDgvTxtBoxCol.ReadOnly = true;
            this.BornDateDgvTxtBoxCol.Width = 125;
            // 
            // BornPlaceDgvTxtBoxCol
            // 
            this.BornPlaceDgvTxtBoxCol.HeaderText = "Lieu de naissance";
            this.BornPlaceDgvTxtBoxCol.MinimumWidth = 6;
            this.BornPlaceDgvTxtBoxCol.Name = "BornPlaceDgvTxtBoxCol";
            this.BornPlaceDgvTxtBoxCol.ReadOnly = true;
            this.BornPlaceDgvTxtBoxCol.Width = 125;
            // 
            // GenderDgvTxtBoxCol
            // 
            this.GenderDgvTxtBoxCol.HeaderText = "Genre";
            this.GenderDgvTxtBoxCol.MinimumWidth = 6;
            this.GenderDgvTxtBoxCol.Name = "GenderDgvTxtBoxCol";
            this.GenderDgvTxtBoxCol.ReadOnly = true;
            this.GenderDgvTxtBoxCol.Width = 125;
            // 
            // FatherNameDgvTxtBoxCol
            // 
            this.FatherNameDgvTxtBoxCol.HeaderText = "Nom du père";
            this.FatherNameDgvTxtBoxCol.MinimumWidth = 6;
            this.FatherNameDgvTxtBoxCol.Name = "FatherNameDgvTxtBoxCol";
            this.FatherNameDgvTxtBoxCol.ReadOnly = true;
            this.FatherNameDgvTxtBoxCol.Width = 125;
            // 
            // MotherNameDgvTxtBoxCol
            // 
            this.MotherNameDgvTxtBoxCol.HeaderText = "Nom de la mère";
            this.MotherNameDgvTxtBoxCol.MinimumWidth = 6;
            this.MotherNameDgvTxtBoxCol.Name = "MotherNameDgvTxtBoxCol";
            this.MotherNameDgvTxtBoxCol.ReadOnly = true;
            this.MotherNameDgvTxtBoxCol.Width = 125;
            // 
            // IssueDateDgvTxtBoxCol
            // 
            this.IssueDateDgvTxtBoxCol.HeaderText = "Date de délivrance";
            this.IssueDateDgvTxtBoxCol.MinimumWidth = 6;
            this.IssueDateDgvTxtBoxCol.Name = "IssueDateDgvTxtBoxCol";
            this.IssueDateDgvTxtBoxCol.ReadOnly = true;
            this.IssueDateDgvTxtBoxCol.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.IssueDateDgvTxtBoxCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IssueDateDgvTxtBoxCol.Width = 125;
            // 
            // ExpiredDateDgvTxtBoxCol
            // 
            this.ExpiredDateDgvTxtBoxCol.HeaderText = "Date d\'expiration";
            this.ExpiredDateDgvTxtBoxCol.MinimumWidth = 6;
            this.ExpiredDateDgvTxtBoxCol.Name = "ExpiredDateDgvTxtBoxCol";
            this.ExpiredDateDgvTxtBoxCol.ReadOnly = true;
            this.ExpiredDateDgvTxtBoxCol.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ExpiredDateDgvTxtBoxCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ExpiredDateDgvTxtBoxCol.Width = 125;
            // 
            // PictureDgvImgCol
            // 
            this.PictureDgvImgCol.HeaderText = "Photo";
            this.PictureDgvImgCol.MinimumWidth = 6;
            this.PictureDgvImgCol.Name = "PictureDgvImgCol";
            this.PictureDgvImgCol.ReadOnly = true;
            this.PictureDgvImgCol.Width = 125;
            // 
            // SearchTxtBox
            // 
            this.SearchTxtBox.Location = new System.Drawing.Point(31, 221);
            this.SearchTxtBox.Name = "SearchTxtBox";
            this.SearchTxtBox.Size = new System.Drawing.Size(618, 22);
            this.SearchTxtBox.TabIndex = 1;
            this.SearchTxtBox.TextChanged += new System.EventHandler(this.SearchTxtBox_TextChanged);
            // 
            // NewBtn
            // 
            this.NewBtn.Location = new System.Drawing.Point(902, 221);
            this.NewBtn.Name = "NewBtn";
            this.NewBtn.Size = new System.Drawing.Size(217, 23);
            this.NewBtn.TabIndex = 2;
            this.NewBtn.Text = "Nouveau";
            this.NewBtn.UseVisualStyleBackColor = true;
            this.NewBtn.Click += new System.EventHandler(this.NewBtn_Click);
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.Location = new System.Drawing.Point(1134, 220);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(217, 23);
            this.UpdateBtn.TabIndex = 3;
            this.UpdateBtn.Text = "Modifier";
            this.UpdateBtn.UseVisualStyleBackColor = true;
            this.UpdateBtn.Click += new System.EventHandler(this.UpdateBtn_Click);
            // 
            // RefreshBtn
            // 
            this.RefreshBtn.Location = new System.Drawing.Point(669, 221);
            this.RefreshBtn.Name = "RefreshBtn";
            this.RefreshBtn.Size = new System.Drawing.Size(217, 23);
            this.RefreshBtn.TabIndex = 4;
            this.RefreshBtn.Text = "Rafraîchir";
            this.RefreshBtn.UseVisualStyleBackColor = true;
            this.RefreshBtn.Click += new System.EventHandler(this.RefreshBtn_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(1366, 220);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(217, 23);
            this.DeleteBtn.TabIndex = 5;
            this.DeleteBtn.Text = "Supprimer";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // NicListFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 754);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.RefreshBtn);
            this.Controls.Add(this.UpdateBtn);
            this.Controls.Add(this.NewBtn);
            this.Controls.Add(this.SearchTxtBox);
            this.Controls.Add(this.DataGridView);
            this.Controls.Add(this.TitleLbl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NicListFrm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.DataGridView DataGridView;
        private System.Windows.Forms.TextBox SearchTxtBox;
        private System.Windows.Forms.Button NewBtn;
        private System.Windows.Forms.Button UpdateBtn;
        private System.Windows.Forms.Button RefreshBtn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn NamdDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn SurnameDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn HeightDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfessionDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn BornDateDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn BornPlaceDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn GenderDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn FatherNameDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn MotherNameDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn IssueDateDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExpiredDateDgvTxtBoxCol;
        private System.Windows.Forms.DataGridViewImageColumn PictureDgvImgCol;
        private System.Windows.Forms.Button DeleteBtn;
    }
}