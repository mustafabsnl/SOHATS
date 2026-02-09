namespace SOHATS
{
    partial class DosyaBul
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
            this.btnAra = new System.Windows.Forms.Button();
            this.lblKriter = new System.Windows.Forms.Label();
            this.cmbAramaKriteri = new System.Windows.Forms.ComboBox();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.dgvHastalar = new System.Windows.Forms.DataGridView();
            this.colTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DosyaNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDogumYeri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(713, 10);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 23);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Bul";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // lblKriter
            // 
            this.lblKriter.AutoSize = true;
            this.lblKriter.Location = new System.Drawing.Point(23, 15);
            this.lblKriter.Name = "lblKriter";
            this.lblKriter.Size = new System.Drawing.Size(83, 16);
            this.lblKriter.TabIndex = 2;
            this.lblKriter.Text = "Arama Kriteri";
            this.lblKriter.Click += new System.EventHandler(this.lblKriter_Click);
            // 
            // cmbAramaKriteri
            // 
            this.cmbAramaKriteri.FormattingEnabled = true;
            this.cmbAramaKriteri.Location = new System.Drawing.Point(112, 10);
            this.cmbAramaKriteri.Name = "cmbAramaKriteri";
            this.cmbAramaKriteri.Size = new System.Drawing.Size(221, 24);
            this.cmbAramaKriteri.TabIndex = 3;
            this.cmbAramaKriteri.SelectedIndexChanged += new System.EventHandler(this.cmbAramaKriteri_SelectedIndexChanged);
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(339, 10);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(368, 22);
            this.txtArama.TabIndex = 4;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // dgvHastalar
            // 
            this.dgvHastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHastalar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTC,
            this.DosyaNo,
            this.colAd,
            this.colSoyad,
            this.colDogumYeri});
            this.dgvHastalar.Location = new System.Drawing.Point(12, 42);
            this.dgvHastalar.MultiSelect = false;
            this.dgvHastalar.Name = "dgvHastalar";
            this.dgvHastalar.ReadOnly = true;
            this.dgvHastalar.RowHeadersWidth = 51;
            this.dgvHastalar.RowTemplate.Height = 24;
            this.dgvHastalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastalar.Size = new System.Drawing.Size(776, 396);
            this.dgvHastalar.TabIndex = 5;
            this.dgvHastalar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dgvHastalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHastalar_CellDoubleClick);
            // 
            // colTC
            // 
            this.colTC.DataPropertyName = "tckimlikno";
            this.colTC.HeaderText = "TC";
            this.colTC.MinimumWidth = 6;
            this.colTC.Name = "colTC";
            this.colTC.ReadOnly = true;
            this.colTC.Width = 125;
            // 
            // DosyaNo
            // 
            this.DosyaNo.DataPropertyName = "dosyano";
            this.DosyaNo.HeaderText = "Dosya No";
            this.DosyaNo.MinimumWidth = 6;
            this.DosyaNo.Name = "DosyaNo";
            this.DosyaNo.ReadOnly = true;
            this.DosyaNo.Width = 125;
            // 
            // colAd
            // 
            this.colAd.DataPropertyName = "ad";
            this.colAd.HeaderText = "Ad";
            this.colAd.MinimumWidth = 6;
            this.colAd.Name = "colAd";
            this.colAd.ReadOnly = true;
            this.colAd.Width = 125;
            // 
            // colSoyad
            // 
            this.colSoyad.DataPropertyName = "soyad";
            this.colSoyad.HeaderText = "Soyad";
            this.colSoyad.MinimumWidth = 6;
            this.colSoyad.Name = "colSoyad";
            this.colSoyad.ReadOnly = true;
            this.colSoyad.Width = 125;
            // 
            // colDogumYeri
            // 
            this.colDogumYeri.DataPropertyName = "dogumyeri";
            this.colDogumYeri.HeaderText = "Doğum Yeri";
            this.colDogumYeri.MinimumWidth = 6;
            this.colDogumYeri.Name = "colDogumYeri";
            this.colDogumYeri.ReadOnly = true;
            this.colDogumYeri.Width = 125;
            // 
            // DosyaBul
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvHastalar);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.cmbAramaKriteri);
            this.Controls.Add(this.lblKriter);
            this.Controls.Add(this.btnAra);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "DosyaBul";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dosya Bul";
            this.Load += new System.EventHandler(this.DosyaBul_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Label lblKriter;
        private System.Windows.Forms.ComboBox cmbAramaKriteri;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.DataGridView dgvHastalar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn DosyaNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDogumYeri;
    }
}