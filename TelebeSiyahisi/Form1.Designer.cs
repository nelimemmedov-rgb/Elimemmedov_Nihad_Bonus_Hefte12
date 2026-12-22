namespace TelebeSiyahisi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lstErrors = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            // btnLoad
            this.btnLoad.Location = new System.Drawing.Point(20, 16);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(140, 38);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Faylı yüklə";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(178, 25);
            this.lblStatus.Text = "Tələbə siyahısını yükləmək üçün düyməni basın.";
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(30, 64, 88);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 0);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.AutoSize = true;
            // dgvStudents
            this.dgvStudents.Location = new System.Drawing.Point(20, 70);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.Size = new System.Drawing.Size(740, 154);
            this.dgvStudents.TabIndex = 2;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.RowTemplate.Height = 36;
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.EnableHeadersVisualStyles = false;
            this.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStudents.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStudents.GridColor = System.Drawing.Color.FromArgb(218, 227, 234);
            headerStyle.BackColor = System.Drawing.Color.FromArgb(32, 74, 95);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(32, 74, 95);
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 7, 0, 7);
            this.dgvStudents.ColumnHeadersDefaultCellStyle = headerStyle;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(28, 46, 60);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(209, 233, 244);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 55, 74);
            rowStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvStudents.DefaultCellStyle = rowStyle;
            alternateStyle.BackColor = System.Drawing.Color.FromArgb(240, 246, 249);
            this.dgvStudents.AlternatingRowsDefaultCellStyle = alternateStyle;
            this.dgvStudents.AutoGenerateColumns = false;
            this.dgvStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colName, this.colAge, this.colEmail});
            // colName
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "Ad və soyad";
            this.colName.Name = "colName";
            this.colName.FillWeight = 42F;
            this.colName.ReadOnly = true;
            // colAge
            this.colAge.DataPropertyName = "Age";
            this.colAge.HeaderText = "Yaş";
            this.colAge.Name = "colAge";
            this.colAge.FillWeight = 15F;
            this.colAge.ReadOnly = true;
            // colEmail
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.HeaderText = "E-poçt ünvanı";
            this.colEmail.Name = "colEmail";
            this.colEmail.FillWeight = 43F;
            this.colEmail.ReadOnly = true;
            // lstErrors
            this.lstErrors.Location = new System.Drawing.Point(20, 240);
            this.lstErrors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstErrors.ForeColor = System.Drawing.Color.FromArgb(133, 48, 32);
            this.lstErrors.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.lstErrors.Name = "lstErrors";
            this.lstErrors.Size = new System.Drawing.Size(740, 102);
            this.lstErrors.TabIndex = 3;
            this.lstErrors.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstErrors.HorizontalScrollbar = true;
            this.lstErrors.IntegralHeight = false;
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 362);
            this.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lstErrors);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(660, 390);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tələbə Siyahısı İdxalçısı";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.ListBox lstErrors;
    }
}
