namespace SOHATS
{
    partial class KulTanit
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
            this.lblKullaniciKodu = new System.Windows.Forms.Label();
            this.cmbKullaniciKodu = new System.Windows.Forms.ComboBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKullaniciKodu
            // 
            this.lblKullaniciKodu.AutoSize = true;
            this.lblKullaniciKodu.Location = new System.Drawing.Point(118, 157);
            this.lblKullaniciKodu.Name = "lblKullaniciKodu";
            this.lblKullaniciKodu.Size = new System.Drawing.Size(90, 16);
            this.lblKullaniciKodu.TabIndex = 0;
            this.lblKullaniciKodu.Text = "Kullanıcı Kodu";
            // 
            // cmbKullaniciKodu
            // 
            this.cmbKullaniciKodu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKullaniciKodu.FormattingEnabled = true;
            this.cmbKullaniciKodu.Location = new System.Drawing.Point(228, 154);
            this.cmbKullaniciKodu.Name = "cmbKullaniciKodu";
            this.cmbKullaniciKodu.Size = new System.Drawing.Size(175, 24);
            this.cmbKullaniciKodu.TabIndex = 0;
            this.cmbKullaniciKodu.SelectedIndexChanged += new System.EventHandler(this.cmbKullaniciKodu_SelectionChangeCommitted);
            // 
            // btnYeni
            // 
            this.btnYeni.Location = new System.Drawing.Point(228, 203);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(175, 23);
            this.btnYeni.TabIndex = 1;
            this.btnYeni.Text = "Yeni Kullanıcı Ekle";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // KulTanit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.cmbKullaniciKodu);
            this.Controls.Add(this.lblKullaniciKodu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KulTanit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SOHATS - Kullanıcı Tanıtma";
            this.Load += new System.EventHandler(this.KulTanit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKullaniciKodu;
        private System.Windows.Forms.ComboBox cmbKullaniciKodu;
        private System.Windows.Forms.Button btnYeni;
    }
}