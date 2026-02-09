namespace SOHATS
{
    partial class HastaProcess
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HastaProcess));
            this.label1 = new System.Windows.Forms.Label();
            this.txtDosyaNo = new System.Windows.Forms.TextBox();
            this.btnBul = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpSevkTarihi = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOncekiIslemler = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txtHastaAdi = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtKurumAdi = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtHastaSoyadi = new System.Windows.Forms.TextBox();
            this.btnHastaBilgileri = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbPoliklinik = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbYapilanIslem = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.nudMiktar = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSiraNo = new System.Windows.Forms.TextBox();
            this.txtBirimFiyat = new System.Windows.Forms.TextBox();
            this.dgvIslemler = new System.Windows.Forms.DataGridView();
            this.poliklinik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sira = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yapilanislem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.drkod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.miktar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.birimfiyat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnSecSil = new System.Windows.Forms.Button();
            this.btnTaburcu = new System.Windows.Forms.Button();
            this.btnYazdir = new System.Windows.Forms.Button();
            this.btnBaskiOnizleme = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.lblToplam = new System.Windows.Forms.Label();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudMiktar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dosya No";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtDosyaNo
            // 
            this.txtDosyaNo.Location = new System.Drawing.Point(76, 20);
            this.txtDosyaNo.Name = "txtDosyaNo";
            this.txtDosyaNo.Size = new System.Drawing.Size(111, 22);
            this.txtDosyaNo.TabIndex = 1;
            this.txtDosyaNo.TextChanged += new System.EventHandler(this.txtDosyaNo_TextChanged);
            // 
            // btnBul
            // 
            this.btnBul.Location = new System.Drawing.Point(193, 20);
            this.btnBul.Name = "btnBul";
            this.btnBul.Size = new System.Drawing.Size(75, 23);
            this.btnBul.TabIndex = 2;
            this.btnBul.Text = "Bul";
            this.btnBul.UseVisualStyleBackColor = true;
            this.btnBul.Click += new System.EventHandler(this.btnBul_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Sevk Tarihi";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dtpSevkTarihi
            // 
            this.dtpSevkTarihi.Location = new System.Drawing.Point(87, 49);
            this.dtpSevkTarihi.Name = "dtpSevkTarihi";
            this.dtpSevkTarihi.Size = new System.Drawing.Size(181, 22);
            this.dtpSevkTarihi.TabIndex = 4;
            this.dtpSevkTarihi.ValueChanged += new System.EventHandler(this.dtpSevkTarihi_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Önceki İşlemler";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnOncekiIslemler
            // 
            this.btnOncekiIslemler.Location = new System.Drawing.Point(213, 77);
            this.btnOncekiIslemler.Name = "btnOncekiIslemler";
            this.btnOncekiIslemler.Size = new System.Drawing.Size(55, 23);
            this.btnOncekiIslemler.TabIndex = 6;
            this.btnOncekiIslemler.Text = "Git";
            this.btnOncekiIslemler.UseVisualStyleBackColor = true;
            this.btnOncekiIslemler.Click += new System.EventHandler(this.btnOncekiIslemler_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(99, 77);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(112, 24);
            this.comboBox1.TabIndex = 7;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtHastaAdi
            // 
            this.txtHastaAdi.Location = new System.Drawing.Point(378, 20);
            this.txtHastaAdi.Name = "txtHastaAdi";
            this.txtHastaAdi.ReadOnly = true;
            this.txtHastaAdi.Size = new System.Drawing.Size(168, 22);
            this.txtHastaAdi.TabIndex = 8;
            this.txtHastaAdi.TextChanged += new System.EventHandler(this.txtHastaAdi_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(285, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Hasta Adı";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(285, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Soyadı";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtKurumAdi
            // 
            this.txtKurumAdi.Location = new System.Drawing.Point(378, 75);
            this.txtKurumAdi.Name = "txtKurumAdi";
            this.txtKurumAdi.ReadOnly = true;
            this.txtKurumAdi.Size = new System.Drawing.Size(168, 22);
            this.txtKurumAdi.TabIndex = 10;
            this.txtKurumAdi.TextChanged += new System.EventHandler(this.txtKurumAdi_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(285, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Kurum Adı";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtHastaSoyadi
            // 
            this.txtHastaSoyadi.Location = new System.Drawing.Point(378, 47);
            this.txtHastaSoyadi.Name = "txtHastaSoyadi";
            this.txtHastaSoyadi.ReadOnly = true;
            this.txtHastaSoyadi.Size = new System.Drawing.Size(168, 22);
            this.txtHastaSoyadi.TabIndex = 12;
            this.txtHastaSoyadi.TextChanged += new System.EventHandler(this.txtHastaSoyadi_TextChanged);
            // 
            // btnHastaBilgileri
            // 
            this.btnHastaBilgileri.Location = new System.Drawing.Point(571, 47);
            this.btnHastaBilgileri.Name = "btnHastaBilgileri";
            this.btnHastaBilgileri.Size = new System.Drawing.Size(217, 49);
            this.btnHastaBilgileri.TabIndex = 14;
            this.btnHastaBilgileri.Text = "Hasta Bilgileri";
            this.btnHastaBilgileri.UseVisualStyleBackColor = true;
            this.btnHastaBilgileri.Click += new System.EventHandler(this.btnHastaBilgileri_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(575, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(208, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "Sağlık Ocağı Hasta Takip Sistemi";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(45, 116);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Poliklinik";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // cmbPoliklinik
            // 
            this.cmbPoliklinik.FormattingEnabled = true;
            this.cmbPoliklinik.Location = new System.Drawing.Point(12, 135);
            this.cmbPoliklinik.Name = "cmbPoliklinik";
            this.cmbPoliklinik.Size = new System.Drawing.Size(121, 24);
            this.cmbPoliklinik.TabIndex = 17;
            this.cmbPoliklinik.SelectedIndexChanged += new System.EventHandler(this.cmbPoliklinik_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(174, 116);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 16);
            this.label9.TabIndex = 18;
            this.label9.Text = "Sıra No";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // cmbYapilanIslem
            // 
            this.cmbYapilanIslem.FormattingEnabled = true;
            this.cmbYapilanIslem.Location = new System.Drawing.Point(266, 135);
            this.cmbYapilanIslem.Name = "cmbYapilanIslem";
            this.cmbYapilanIslem.Size = new System.Drawing.Size(154, 24);
            this.cmbYapilanIslem.TabIndex = 21;
            this.cmbYapilanIslem.SelectedIndexChanged += new System.EventHandler(this.cmbYapilanIslem_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(306, 116);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(88, 16);
            this.label10.TabIndex = 20;
            this.label10.Text = "Yapılan İşlem";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // cmbDoktor
            // 
            this.cmbDoktor.FormattingEnabled = true;
            this.cmbDoktor.Location = new System.Drawing.Point(426, 135);
            this.cmbDoktor.Name = "cmbDoktor";
            this.cmbDoktor.Size = new System.Drawing.Size(87, 24);
            this.cmbDoktor.TabIndex = 23;
            this.cmbDoktor.SelectedIndexChanged += new System.EventHandler(this.cmbDoktor_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(444, 116);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 16);
            this.label11.TabIndex = 22;
            this.label11.Text = "Dr. Kodu";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // nudMiktar
            // 
            this.nudMiktar.Location = new System.Drawing.Point(519, 135);
            this.nudMiktar.Name = "nudMiktar";
            this.nudMiktar.Size = new System.Drawing.Size(75, 22);
            this.nudMiktar.TabIndex = 24;
            this.nudMiktar.ValueChanged += new System.EventHandler(this.nudMiktar_ValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(528, 116);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(43, 16);
            this.label12.TabIndex = 25;
            this.label12.Text = "Miktar";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(613, 116);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 16);
            this.label13.TabIndex = 26;
            this.label13.Text = "Birim Fiyat";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // txtSiraNo
            // 
            this.txtSiraNo.Location = new System.Drawing.Point(139, 137);
            this.txtSiraNo.Name = "txtSiraNo";
            this.txtSiraNo.ReadOnly = true;
            this.txtSiraNo.Size = new System.Drawing.Size(121, 22);
            this.txtSiraNo.TabIndex = 27;
            this.txtSiraNo.TextChanged += new System.EventHandler(this.txtSiraNo_TextChanged);
            // 
            // txtBirimFiyat
            // 
            this.txtBirimFiyat.Location = new System.Drawing.Point(600, 137);
            this.txtBirimFiyat.Name = "txtBirimFiyat";
            this.txtBirimFiyat.Size = new System.Drawing.Size(89, 22);
            this.txtBirimFiyat.TabIndex = 28;
            this.txtBirimFiyat.TextChanged += new System.EventHandler(this.txtBirimFiyat_TextChanged);
            // 
            // dgvIslemler
            // 
            this.dgvIslemler.AllowUserToAddRows = false;
            this.dgvIslemler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIslemler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.poliklinik,
            this.sira,
            this.saat,
            this.yapilanislem,
            this.drkod,
            this.miktar,
            this.birimfiyat});
            this.dgvIslemler.Location = new System.Drawing.Point(12, 178);
            this.dgvIslemler.MultiSelect = false;
            this.dgvIslemler.Name = "dgvIslemler";
            this.dgvIslemler.ReadOnly = true;
            this.dgvIslemler.RowHeadersWidth = 51;
            this.dgvIslemler.RowTemplate.Height = 24;
            this.dgvIslemler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIslemler.Size = new System.Drawing.Size(776, 190);
            this.dgvIslemler.TabIndex = 30;
            this.dgvIslemler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIslemler_CellContentClick);
            // 
            // poliklinik
            // 
            this.poliklinik.DataPropertyName = "poliklinik";
            this.poliklinik.HeaderText = "POLİKLİNİK";
            this.poliklinik.MinimumWidth = 6;
            this.poliklinik.Name = "poliklinik";
            this.poliklinik.ReadOnly = true;
            this.poliklinik.Width = 120;
            // 
            // sira
            // 
            this.sira.DataPropertyName = "sira";
            this.sira.HeaderText = "SIRA NO";
            this.sira.MinimumWidth = 6;
            this.sira.Name = "sira";
            this.sira.ReadOnly = true;
            this.sira.Width = 60;
            // 
            // saat
            // 
            this.saat.DataPropertyName = "saat";
            this.saat.HeaderText = "SAAT";
            this.saat.MinimumWidth = 6;
            this.saat.Name = "saat";
            this.saat.ReadOnly = true;
            this.saat.Width = 70;
            // 
            // yapilanislem
            // 
            this.yapilanislem.DataPropertyName = "yapilanislem";
            this.yapilanislem.HeaderText = "YAPILAN İŞLEM";
            this.yapilanislem.MinimumWidth = 6;
            this.yapilanislem.Name = "yapilanislem";
            this.yapilanislem.ReadOnly = true;
            this.yapilanislem.Width = 200;
            // 
            // drkod
            // 
            this.drkod.DataPropertyName = "drkod";
            this.drkod.HeaderText = "DR. KODU";
            this.drkod.MinimumWidth = 6;
            this.drkod.Name = "drkod";
            this.drkod.ReadOnly = true;
            this.drkod.Width = 80;
            // 
            // miktar
            // 
            this.miktar.DataPropertyName = "miktar";
            this.miktar.HeaderText = "MİKTAR";
            this.miktar.MinimumWidth = 6;
            this.miktar.Name = "miktar";
            this.miktar.ReadOnly = true;
            this.miktar.Width = 60;
            // 
            // birimfiyat
            // 
            this.birimfiyat.DataPropertyName = "birimfiyat";
            this.birimfiyat.HeaderText = "BİRİM FİYATI";
            this.birimfiyat.MinimumWidth = 6;
            this.birimfiyat.Name = "birimfiyat";
            this.birimfiyat.ReadOnly = true;
            this.birimfiyat.Width = 90;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(695, 118);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(93, 41);
            this.btnEkle.TabIndex = 29;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(695, 404);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(93, 41);
            this.btnCikis.TabIndex = 31;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnYeni
            // 
            this.btnYeni.Location = new System.Drawing.Point(12, 404);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(93, 41);
            this.btnYeni.TabIndex = 32;
            this.btnYeni.Text = "Yeni";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnSecSil
            // 
            this.btnSecSil.Location = new System.Drawing.Point(111, 404);
            this.btnSecSil.Name = "btnSecSil";
            this.btnSecSil.Size = new System.Drawing.Size(93, 41);
            this.btnSecSil.TabIndex = 33;
            this.btnSecSil.Text = "Seç - Sil";
            this.btnSecSil.UseVisualStyleBackColor = true;
            this.btnSecSil.Click += new System.EventHandler(this.btnSecSil_Click);
            // 
            // btnTaburcu
            // 
            this.btnTaburcu.Location = new System.Drawing.Point(210, 404);
            this.btnTaburcu.Name = "btnTaburcu";
            this.btnTaburcu.Size = new System.Drawing.Size(93, 41);
            this.btnTaburcu.TabIndex = 34;
            this.btnTaburcu.Text = "Taburcu";
            this.btnTaburcu.UseVisualStyleBackColor = true;
            this.btnTaburcu.Click += new System.EventHandler(this.btnTaburcu_Click);
            // 
            // btnYazdir
            // 
            this.btnYazdir.Location = new System.Drawing.Point(309, 404);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(93, 41);
            this.btnYazdir.TabIndex = 35;
            this.btnYazdir.Text = "Yazdır";
            this.btnYazdir.UseVisualStyleBackColor = true;
            this.btnYazdir.Click += new System.EventHandler(this.btnYazdir_Click);
            // 
            // btnBaskiOnizleme
            // 
            this.btnBaskiOnizleme.Location = new System.Drawing.Point(408, 404);
            this.btnBaskiOnizleme.Name = "btnBaskiOnizleme";
            this.btnBaskiOnizleme.Size = new System.Drawing.Size(138, 41);
            this.btnBaskiOnizleme.TabIndex = 36;
            this.btnBaskiOnizleme.Text = "Baskı Önizleme";
            this.btnBaskiOnizleme.UseVisualStyleBackColor = true;
            this.btnBaskiOnizleme.Click += new System.EventHandler(this.btnBaskiOnizleme_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Text = "Baskı önizleme";
            this.printPreviewDialog1.Visible = false;
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Location = new System.Drawing.Point(568, 371);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(94, 16);
            this.lblToplam.TabIndex = 37;
            this.lblToplam.Text = "Toplam Tutar :";
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.Location = new System.Drawing.Point(668, 371);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.ReadOnly = true;
            this.txtToplamTutar.Size = new System.Drawing.Size(111, 22);
            this.txtToplamTutar.TabIndex = 38;
            this.txtToplamTutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // HastaProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtToplamTutar);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.btnBaskiOnizleme);
            this.Controls.Add(this.btnYazdir);
            this.Controls.Add(this.btnTaburcu);
            this.Controls.Add(this.btnSecSil);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.dgvIslemler);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtBirimFiyat);
            this.Controls.Add(this.txtSiraNo);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.nudMiktar);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmbYapilanIslem);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbPoliklinik);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnHastaBilgileri);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtHastaSoyadi);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtKurumAdi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtHastaAdi);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnOncekiIslemler);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpSevkTarihi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnBul);
            this.Controls.Add(this.txtDosyaNo);
            this.Controls.Add(this.label1);
            this.Name = "HastaProcess";
            this.Text = "HastaProcess";
            this.Load += new System.EventHandler(this.HastaProcess_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudMiktar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDosyaNo;
        private System.Windows.Forms.Button btnBul;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpSevkTarihi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOncekiIslemler;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox txtHastaAdi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtKurumAdi;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtHastaSoyadi;
        private System.Windows.Forms.Button btnHastaBilgileri;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbPoliklinik;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbYapilanIslem;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown nudMiktar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtSiraNo;
        private System.Windows.Forms.TextBox txtBirimFiyat;
        private System.Windows.Forms.DataGridView dgvIslemler;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnSecSil;
        private System.Windows.Forms.Button btnTaburcu;
        private System.Windows.Forms.Button btnYazdir;
        private System.Windows.Forms.Button btnBaskiOnizleme;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.DataGridViewTextBoxColumn poliklinik;
        private System.Windows.Forms.DataGridViewTextBoxColumn sira;
        private System.Windows.Forms.DataGridViewTextBoxColumn saat;
        private System.Windows.Forms.DataGridViewTextBoxColumn yapilanislem;
        private System.Windows.Forms.DataGridViewTextBoxColumn drkod;
        private System.Windows.Forms.DataGridViewTextBoxColumn miktar;
        private System.Windows.Forms.DataGridViewTextBoxColumn birimfiyat;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.TextBox txtToplamTutar;
    }
}