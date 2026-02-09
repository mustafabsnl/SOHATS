namespace SOHATS
{
    partial class Kullanici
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
            this.lblKodu = new System.Windows.Forms.Label();
            this.txtKodu = new System.Windows.Forms.TextBox();
            this.lblTc = new System.Windows.Forms.Label();
            this.txtDogumYeri = new System.Windows.Forms.TextBox();
            this.lblDogumYeri = new System.Windows.Forms.Label();
            this.txtBabaAd = new System.Windows.Forms.TextBox();
            this.lblBabaAd = new System.Windows.Forms.Label();
            this.lblAnneAd = new System.Windows.Forms.Label();
            this.txtEvTel = new System.Windows.Forms.TextBox();
            this.lblEvTel = new System.Windows.Forms.Label();
            this.txtCepTel = new System.Windows.Forms.TextBox();
            this.lblCepTel = new System.Windows.Forms.Label();
            this.txtAnneAd = new System.Windows.Forms.TextBox();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.lblIseBaslama = new System.Windows.Forms.Label();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.lblMaas = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.cmbUnvan = new System.Windows.Forms.TextBox();
            this.lblUnvan = new System.Windows.Forms.Label();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblMedeni = new System.Windows.Forms.Label();
            this.cmbMedeniHal = new System.Windows.Forms.ComboBox();
            this.lblKan = new System.Windows.Forms.Label();
            this.cmbKanGrubu = new System.Windows.Forms.ComboBox();
            this.chkYetkili = new System.Windows.Forms.CheckBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.dtpIseBaslama = new System.Windows.Forms.DateTimePicker();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lblKodu
            // 
            this.lblKodu.AutoSize = true;
            this.lblKodu.Location = new System.Drawing.Point(31, 67);
            this.lblKodu.Name = "lblKodu";
            this.lblKodu.Size = new System.Drawing.Size(90, 16);
            this.lblKodu.TabIndex = 0;
            this.lblKodu.Text = "Kullanıcı Kodu";
            this.lblKodu.Click += new System.EventHandler(this.lblKodu_Click);
            // 
            // txtKodu
            // 
            this.txtKodu.Location = new System.Drawing.Point(175, 64);
            this.txtKodu.MaxLength = 20;
            this.txtKodu.Name = "txtKodu";
            this.txtKodu.ReadOnly = true;
            this.txtKodu.Size = new System.Drawing.Size(140, 22);
            this.txtKodu.TabIndex = 1;
            this.txtKodu.TextChanged += new System.EventHandler(this.txtKodu_TextChanged);
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.Location = new System.Drawing.Point(31, 95);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(130, 16);
            this.lblTc.TabIndex = 2;
            this.lblTc.Text = "T.C. Kimlik Numarası";
            this.lblTc.Click += new System.EventHandler(this.lblTc_Click);
            // 
            // txtDogumYeri
            // 
            this.txtDogumYeri.Location = new System.Drawing.Point(175, 120);
            this.txtDogumYeri.MaxLength = 20;
            this.txtDogumYeri.Name = "txtDogumYeri";
            this.txtDogumYeri.ReadOnly = true;
            this.txtDogumYeri.Size = new System.Drawing.Size(140, 22);
            this.txtDogumYeri.TabIndex = 5;
            this.txtDogumYeri.TextChanged += new System.EventHandler(this.txtDogumYeri_TextChanged);
            // 
            // lblDogumYeri
            // 
            this.lblDogumYeri.AutoSize = true;
            this.lblDogumYeri.Location = new System.Drawing.Point(31, 123);
            this.lblDogumYeri.Name = "lblDogumYeri";
            this.lblDogumYeri.Size = new System.Drawing.Size(78, 16);
            this.lblDogumYeri.TabIndex = 4;
            this.lblDogumYeri.Text = "Doğum Yeri";
            this.lblDogumYeri.Click += new System.EventHandler(this.lblDogumYeri_Click);
            // 
            // txtBabaAd
            // 
            this.txtBabaAd.Location = new System.Drawing.Point(175, 148);
            this.txtBabaAd.MaxLength = 20;
            this.txtBabaAd.Name = "txtBabaAd";
            this.txtBabaAd.ReadOnly = true;
            this.txtBabaAd.Size = new System.Drawing.Size(140, 22);
            this.txtBabaAd.TabIndex = 7;
            this.txtBabaAd.TextChanged += new System.EventHandler(this.txtBabaAd_TextChanged);
            // 
            // lblBabaAd
            // 
            this.lblBabaAd.AutoSize = true;
            this.lblBabaAd.Location = new System.Drawing.Point(31, 151);
            this.lblBabaAd.Name = "lblBabaAd";
            this.lblBabaAd.Size = new System.Drawing.Size(63, 16);
            this.lblBabaAd.TabIndex = 6;
            this.lblBabaAd.Text = "Baba Adı";
            this.lblBabaAd.Click += new System.EventHandler(this.lblBabaAd_Click);
            // 
            // lblAnneAd
            // 
            this.lblAnneAd.AutoSize = true;
            this.lblAnneAd.Location = new System.Drawing.Point(31, 179);
            this.lblAnneAd.Name = "lblAnneAd";
            this.lblAnneAd.Size = new System.Drawing.Size(61, 16);
            this.lblAnneAd.TabIndex = 8;
            this.lblAnneAd.Text = "Anne Adı";
            this.lblAnneAd.Click += new System.EventHandler(this.lblAnneAd_Click);
            // 
            // txtEvTel
            // 
            this.txtEvTel.Location = new System.Drawing.Point(175, 204);
            this.txtEvTel.MaxLength = 20;
            this.txtEvTel.Name = "txtEvTel";
            this.txtEvTel.ReadOnly = true;
            this.txtEvTel.Size = new System.Drawing.Size(140, 22);
            this.txtEvTel.TabIndex = 11;
            this.txtEvTel.TextChanged += new System.EventHandler(this.txtEvTel_TextChanged);
            // 
            // lblEvTel
            // 
            this.lblEvTel.AutoSize = true;
            this.lblEvTel.Location = new System.Drawing.Point(31, 207);
            this.lblEvTel.Name = "lblEvTel";
            this.lblEvTel.Size = new System.Drawing.Size(74, 16);
            this.lblEvTel.TabIndex = 10;
            this.lblEvTel.Text = "Telefon No";
            this.lblEvTel.Click += new System.EventHandler(this.lblEvTel_Click);
            // 
            // txtCepTel
            // 
            this.txtCepTel.Location = new System.Drawing.Point(175, 232);
            this.txtCepTel.MaxLength = 20;
            this.txtCepTel.Name = "txtCepTel";
            this.txtCepTel.ReadOnly = true;
            this.txtCepTel.Size = new System.Drawing.Size(140, 22);
            this.txtCepTel.TabIndex = 13;
            this.txtCepTel.TextChanged += new System.EventHandler(this.txtCepTel_TextChanged);
            // 
            // lblCepTel
            // 
            this.lblCepTel.AutoSize = true;
            this.lblCepTel.Location = new System.Drawing.Point(31, 235);
            this.lblCepTel.Name = "lblCepTel";
            this.lblCepTel.Size = new System.Drawing.Size(37, 16);
            this.lblCepTel.TabIndex = 12;
            this.lblCepTel.Text = "GSM";
            this.lblCepTel.Click += new System.EventHandler(this.lblCepTel_Click);
            // 
            // txtAnneAd
            // 
            this.txtAnneAd.Location = new System.Drawing.Point(175, 176);
            this.txtAnneAd.MaxLength = 20;
            this.txtAnneAd.Name = "txtAnneAd";
            this.txtAnneAd.ReadOnly = true;
            this.txtAnneAd.Size = new System.Drawing.Size(140, 22);
            this.txtAnneAd.TabIndex = 14;
            this.txtAnneAd.TextChanged += new System.EventHandler(this.txtAnneAd_TextChanged);
            // 
            // txtTc
            // 
            this.txtTc.Location = new System.Drawing.Point(175, 92);
            this.txtTc.MaxLength = 20;
            this.txtTc.Name = "txtTc";
            this.txtTc.ReadOnly = true;
            this.txtTc.Size = new System.Drawing.Size(140, 22);
            this.txtTc.TabIndex = 15;
            this.txtTc.TextChanged += new System.EventHandler(this.txtTc_TextChanged);
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(571, 92);
            this.txtAd.MaxLength = 20;
            this.txtAd.Name = "txtAd";
            this.txtAd.ReadOnly = true;
            this.txtAd.Size = new System.Drawing.Size(190, 22);
            this.txtAd.TabIndex = 29;
            this.txtAd.TextChanged += new System.EventHandler(this.txtAd_TextChanged);
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Location = new System.Drawing.Point(426, 238);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(54, 16);
            this.lblCinsiyet.TabIndex = 26;
            this.lblCinsiyet.Text = "Cinsiyet";
            this.lblCinsiyet.Click += new System.EventHandler(this.lblCinsiyet_Click);
            // 
            // lblDogumTarihi
            // 
            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Location = new System.Drawing.Point(427, 207);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(88, 16);
            this.lblDogumTarihi.TabIndex = 24;
            this.lblDogumTarihi.Text = "Doğum Tarihi";
            this.lblDogumTarihi.Click += new System.EventHandler(this.lblDogumTarihi_Click);
            // 
            // lblIseBaslama
            // 
            this.lblIseBaslama.AutoSize = true;
            this.lblIseBaslama.Location = new System.Drawing.Point(427, 179);
            this.lblIseBaslama.Name = "lblIseBaslama";
            this.lblIseBaslama.Size = new System.Drawing.Size(82, 16);
            this.lblIseBaslama.TabIndex = 23;
            this.lblIseBaslama.Text = "İşe Başlama";
            this.lblIseBaslama.Click += new System.EventHandler(this.lblIseBaslama_Click);
            // 
            // txtMaas
            // 
            this.txtMaas.Location = new System.Drawing.Point(571, 148);
            this.txtMaas.MaxLength = 20;
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.ReadOnly = true;
            this.txtMaas.Size = new System.Drawing.Size(190, 22);
            this.txtMaas.TabIndex = 22;
            this.txtMaas.TextChanged += new System.EventHandler(this.txtMaas_TextChanged);
            // 
            // lblMaas
            // 
            this.lblMaas.AutoSize = true;
            this.lblMaas.Location = new System.Drawing.Point(427, 151);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(41, 16);
            this.lblMaas.TabIndex = 21;
            this.lblMaas.Text = "Maaş";
            this.lblMaas.Click += new System.EventHandler(this.lblMaas_Click);
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(571, 120);
            this.txtSoyad.MaxLength = 20;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.ReadOnly = true;
            this.txtSoyad.Size = new System.Drawing.Size(190, 22);
            this.txtSoyad.TabIndex = 20;
            this.txtSoyad.TextChanged += new System.EventHandler(this.txtSoyad_TextChanged);
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(427, 123);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(47, 16);
            this.lblSoyad.TabIndex = 19;
            this.lblSoyad.Text = "Soyad";
            this.lblSoyad.Click += new System.EventHandler(this.lblSoyad_Click);
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(427, 95);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(24, 16);
            this.lblAd.TabIndex = 18;
            this.lblAd.Text = "Ad";
            this.lblAd.Click += new System.EventHandler(this.lblAd_Click);
            // 
            // cmbUnvan
            // 
            this.cmbUnvan.Location = new System.Drawing.Point(571, 64);
            this.cmbUnvan.MaxLength = 20;
            this.cmbUnvan.Name = "cmbUnvan";
            this.cmbUnvan.ReadOnly = true;
            this.cmbUnvan.Size = new System.Drawing.Size(190, 22);
            this.cmbUnvan.TabIndex = 17;
            this.cmbUnvan.TextChanged += new System.EventHandler(this.cmbUnvan_TextChanged);
            // 
            // lblUnvan
            // 
            this.lblUnvan.AutoSize = true;
            this.lblUnvan.Location = new System.Drawing.Point(427, 67);
            this.lblUnvan.Name = "lblUnvan";
            this.lblUnvan.Size = new System.Drawing.Size(46, 16);
            this.lblUnvan.TabIndex = 16;
            this.lblUnvan.Text = "Unvan";
            this.lblUnvan.Click += new System.EventHandler(this.lblUnvan_Click);
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Location = new System.Drawing.Point(501, 237);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(75, 24);
            this.cmbCinsiyet.TabIndex = 30;
            this.cmbCinsiyet.SelectedIndexChanged += new System.EventHandler(this.cmbCinsiyet_SelectedIndexChanged);
            // 
            // lblMedeni
            // 
            this.lblMedeni.AutoSize = true;
            this.lblMedeni.Location = new System.Drawing.Point(594, 240);
            this.lblMedeni.Name = "lblMedeni";
            this.lblMedeni.Size = new System.Drawing.Size(79, 16);
            this.lblMedeni.TabIndex = 31;
            this.lblMedeni.Text = "Medeni Hali";
            this.lblMedeni.Click += new System.EventHandler(this.lblMedeni_Click);
            // 
            // cmbMedeniHal
            // 
            this.cmbMedeniHal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedeniHal.FormattingEnabled = true;
            this.cmbMedeniHal.Location = new System.Drawing.Point(679, 235);
            this.cmbMedeniHal.Name = "cmbMedeniHal";
            this.cmbMedeniHal.Size = new System.Drawing.Size(75, 24);
            this.cmbMedeniHal.TabIndex = 32;
            this.cmbMedeniHal.SelectedIndexChanged += new System.EventHandler(this.cmbMedeniHal_SelectedIndexChanged);
            // 
            // lblKan
            // 
            this.lblKan.AutoSize = true;
            this.lblKan.Location = new System.Drawing.Point(426, 272);
            this.lblKan.Name = "lblKan";
            this.lblKan.Size = new System.Drawing.Size(69, 16);
            this.lblKan.TabIndex = 33;
            this.lblKan.Text = "Kan Grubu";
            this.lblKan.Click += new System.EventHandler(this.lblKan_Click);
            // 
            // cmbKanGrubu
            // 
            this.cmbKanGrubu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKanGrubu.FormattingEnabled = true;
            this.cmbKanGrubu.Location = new System.Drawing.Point(501, 267);
            this.cmbKanGrubu.Name = "cmbKanGrubu";
            this.cmbKanGrubu.Size = new System.Drawing.Size(75, 24);
            this.cmbKanGrubu.TabIndex = 34;
            this.cmbKanGrubu.SelectedIndexChanged += new System.EventHandler(this.cmbKanGrubu_SelectedIndexChanged);
            // 
            // chkYetkili
            // 
            this.chkYetkili.AutoSize = true;
            this.chkYetkili.Location = new System.Drawing.Point(175, 271);
            this.chkYetkili.Name = "chkYetkili";
            this.chkYetkili.Size = new System.Drawing.Size(114, 20);
            this.chkYetkili.TabIndex = 35;
            this.chkYetkili.Text = "yetkili kullanıcı";
            this.chkYetkili.UseVisualStyleBackColor = true;
            this.chkYetkili.CheckedChanged += new System.EventHandler(this.chkYetkili_CheckedChanged);
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(98, 318);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(43, 16);
            this.lblAdres.TabIndex = 36;
            this.lblAdres.Text = "Adres";
            this.lblAdres.Click += new System.EventHandler(this.lblAdres_Click);
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(147, 297);
            this.txtAdres.MaxLength = 255;
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdres.Size = new System.Drawing.Size(594, 63);
            this.txtAdres.TabIndex = 37;
            this.txtAdres.TextChanged += new System.EventHandler(this.txtAdres_TextChanged);
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(144, 369);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(79, 16);
            this.lblUsername.TabIndex = 38;
            this.lblUsername.Text = "Kullanıcı Adı";
            this.lblUsername.Click += new System.EventHandler(this.lblUsername_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(229, 366);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(192, 22);
            this.txtUsername.TabIndex = 39;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(641, 366);
            this.txtSifre.MaxLength = 20;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(100, 22);
            this.txtSifre.TabIndex = 41;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.TextChanged += new System.EventHandler(this.txtSifre_TextChanged);
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(601, 369);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(34, 16);
            this.lblSifre.TabIndex = 40;
            this.lblSifre.Text = "Şifre";
            this.lblSifre.Click += new System.EventHandler(this.lblSifre_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(12, 399);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(75, 39);
            this.btnTemizle.TabIndex = 42;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(93, 399);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 39);
            this.btnGuncelle.TabIndex = 43;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(174, 399);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 39);
            this.btnSil.TabIndex = 44;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(713, 399);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(75, 39);
            this.btnCikis.TabIndex = 45;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // dtpIseBaslama
            // 
            this.dtpIseBaslama.Location = new System.Drawing.Point(571, 176);
            this.dtpIseBaslama.Name = "dtpIseBaslama";
            this.dtpIseBaslama.Size = new System.Drawing.Size(190, 22);
            this.dtpIseBaslama.TabIndex = 46;
            // 
            // dtpDogumTarihi
            // 
            this.dtpDogumTarihi.Location = new System.Drawing.Point(571, 201);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(190, 22);
            this.dtpDogumTarihi.TabIndex = 47;
            // 
            // Kullanici
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 450);
            this.Controls.Add(this.dtpDogumTarihi);
            this.Controls.Add(this.dtpIseBaslama);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.chkYetkili);
            this.Controls.Add(this.cmbKanGrubu);
            this.Controls.Add(this.lblKan);
            this.Controls.Add(this.cmbMedeniHal);
            this.Controls.Add(this.lblMedeni);
            this.Controls.Add(this.cmbCinsiyet);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblCinsiyet);
            this.Controls.Add(this.lblDogumTarihi);
            this.Controls.Add(this.lblIseBaslama);
            this.Controls.Add(this.txtMaas);
            this.Controls.Add(this.lblMaas);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.cmbUnvan);
            this.Controls.Add(this.lblUnvan);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.txtAnneAd);
            this.Controls.Add(this.txtCepTel);
            this.Controls.Add(this.lblCepTel);
            this.Controls.Add(this.txtEvTel);
            this.Controls.Add(this.lblEvTel);
            this.Controls.Add(this.lblAnneAd);
            this.Controls.Add(this.txtBabaAd);
            this.Controls.Add(this.lblBabaAd);
            this.Controls.Add(this.txtDogumYeri);
            this.Controls.Add(this.lblDogumYeri);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.txtKodu);
            this.Controls.Add(this.lblKodu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Kullanici";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Tanıtma";
            this.Load += new System.EventHandler(this.Kullanici_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKodu;
        private System.Windows.Forms.TextBox txtKodu;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtDogumYeri;
        private System.Windows.Forms.Label lblDogumYeri;
        private System.Windows.Forms.TextBox txtBabaAd;
        private System.Windows.Forms.Label lblBabaAd;
        private System.Windows.Forms.Label lblAnneAd;
        private System.Windows.Forms.TextBox txtEvTel;
        private System.Windows.Forms.Label lblEvTel;
        private System.Windows.Forms.TextBox txtCepTel;
        private System.Windows.Forms.Label lblCepTel;
        private System.Windows.Forms.TextBox txtAnneAd;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.Label lblIseBaslama;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox cmbUnvan;
        private System.Windows.Forms.Label lblUnvan;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.Label lblMedeni;
        private System.Windows.Forms.ComboBox cmbMedeniHal;
        private System.Windows.Forms.Label lblKan;
        private System.Windows.Forms.ComboBox cmbKanGrubu;
        private System.Windows.Forms.CheckBox chkYetkili;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.DateTimePicker dtpIseBaslama;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
    }
}