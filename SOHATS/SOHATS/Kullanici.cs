using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class Kullanici : Form
    {
        bool kayitVar = false;
        bool yeniKayit = false;

        string OkuString(SqlDataReader dr, string kolon) //verileri güvenli şekilde çekmek için bir tür kontrol
        {
            return dr[kolon] == DBNull.Value ? "" : dr[kolon].ToString();
        }

        DateTime OkuTarih(SqlDataReader dr, string alan)
        {
            if (dr[alan] == DBNull.Value)
                return DateTime.Today;   

            return Convert.ToDateTime(dr[alan]);
        }


        string gelenKod;

        public Kullanici()   //bu normal şekilde form açmayı sağlıyor
        {
            InitializeComponent();
        }

        public Kullanici(string kod)  //Formu belirli bir kullanıcıyı düzenlemek için açmaya yarar
        {
            InitializeComponent();
            gelenKod = kod;
        }
        void KullaniciGetir(string kod)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM kullanici WHERE kodu = @kodu",
                    con
                );

                cmd.Parameters.AddWithValue("@kodu", kod);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    kayitVar = true;
                    txtKodu.Text = OkuString(dr, "kodu");
                    txtTc.Text = OkuString(dr, "tckimlikno");
                    txtDogumYeri.Text = OkuString(dr, "dogumyeri");
                    txtBabaAd.Text = OkuString(dr, "babaad");
                    txtAnneAd.Text = OkuString(dr, "annead");

                    txtEvTel.Text = OkuString(dr, "evtel");
                    txtCepTel.Text = OkuString(dr, "ceptel");

                    txtAd.Text = OkuString(dr, "ad");
                    txtSoyad.Text = OkuString(dr, "soyad");
                    txtMaas.Text = OkuString(dr, "maas");

                    txtAdres.Text = OkuString(dr, "adres");
                    txtUsername.Text = OkuString(dr, "username");
                    txtAd.Text = OkuString(dr, "username");
                    txtSifre.Text = OkuString(dr, "sifre");

                    chkYetkili.Checked = OkuString(dr, "yetki") == "True";

                    cmbUnvan.Text = OkuString(dr, "unvan");
                    cmbCinsiyet.Text = OkuString(dr, "cinsiyet");
                    cmbKanGrubu.Text = OkuString(dr, "kangrubu");
                    cmbMedeniHal.Text = OkuString(dr, "medenihal");

                    dtpIseBaslama.Value = OkuTarih(dr, "isebaslama");
                    dtpDogumTarihi.Value = OkuTarih(dr, "dogumtarihi");
                }
            }
        }


        public void YeniKayitModu()
        {
            yeniKayit = true;

            AlanlariKilitle(false);
            Temizle();

            txtKodu.Text = YeniKullaniciKoduUret();
            txtKodu.Enabled = false;             
        }



        private void Kullanici_Load(object sender, EventArgs e)
        {
            // 🔹 ComboBox içerikleri
            cmbCinsiyet.Items.Clear();
            cmbCinsiyet.Items.AddRange(new string[] { "Erkek", "Kadın" });

            cmbMedeniHal.Items.Clear();
            cmbMedeniHal.Items.AddRange(new string[] { "Bekar", "Evli" });

            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(new string[]
            {
        "A+", "A-",
        "B+", "B-",
        "AB+", "AB-",
        "0+", "0-"
            });

            if (!string.IsNullOrEmpty(gelenKod))
            {
                yeniKayit = false;      
                AlanlariKilitle(false);
                KullaniciGetir(gelenKod);
            }
        }


        public static bool GirisKontrol(string kadi, string sifre)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM kullanici WHERE username=@k AND sifre=@s",
                    con
                );

                cmd.Parameters.AddWithValue("@k", kadi);
                cmd.Parameters.AddWithValue("@s", sifre);

                con.Open();
                int sayi = (int)cmd.ExecuteScalar();
                return sayi > 0;
            }
        }

        private void lblKodu_Click(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!kayitVar) return;

            if (MessageBox.Show("Silmek istiyor musunuz?", "Onay",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM kullanici WHERE kodu=@k",
                    con
                );
                cmd.Parameters.AddWithValue("@k", txtKodu.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Silindi");
            Close();
        }
        void AlanlariKilitle(bool kilitli)
        {
            foreach (Control c in this.Controls)//formu sadece okuma moduna alıyoruz
            {
                if (c is TextBox)
                    ((TextBox)c).ReadOnly = kilitli;

                if (c is ComboBox || c is DateTimePicker)
                    c.Enabled = !kilitli;
            }

            chkYetkili.Enabled = !kilitli;

            txtKodu.ReadOnly = true;
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd;

                if (yeniKayit)
                {
                    cmd = new SqlCommand(@"
                INSERT INTO kullanici
                (kodu, ad, soyad, tckimlikno, dogumyeri, babaad, annead,
                 evtel, ceptel, adres, unvan, maas, cinsiyet, kangrubu,
                 medenihal, isebaslama, dogumtarihi, username, sifre, yetki)
                VALUES
                (@kodu, @ad, @soyad, @tc, @dogumyeri, @babaad, @annead,
                 @evtel, @ceptel, @adres, @unvan, @maas, @cinsiyet, @kangrubu,
                 @medenihal, @isebaslama, @dogumtarihi, @username, @sifre, @yetki)
            ", con);
                }
                else
                {
                    cmd = new SqlCommand(@"
                UPDATE kullanici SET
                    ad=@ad,
                    soyad=@soyad,
                    tckimlikno=@tc,
                    dogumyeri=@dogumyeri,
                    babaad=@babaad,
                    annead=@annead,
                    evtel=@evtel,
                    ceptel=@ceptel,
                    adres=@adres,
                    unvan=@unvan,
                    maas=@maas,
                    cinsiyet=@cinsiyet,
                    kangrubu=@kangrubu,
                    medenihal=@medenihal,
                    isebaslama=@isebaslama,
                    dogumtarihi=@dogumtarihi,
                    username=@username,
                    sifre=@sifre,
                    yetki=@yetki
                WHERE kodu=@kodu
            ", con);
                }

                cmd.Parameters.AddWithValue("@kodu", txtKodu.Text);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@tc", txtTc.Text);
                cmd.Parameters.AddWithValue("@dogumyeri", txtDogumYeri.Text);
                cmd.Parameters.AddWithValue("@babaad", txtBabaAd.Text);
                cmd.Parameters.AddWithValue("@annead", txtAnneAd.Text);
                cmd.Parameters.AddWithValue("@evtel", txtEvTel.Text);
                cmd.Parameters.AddWithValue("@ceptel", txtCepTel.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text);
                cmd.Parameters.AddWithValue("@unvan", cmbUnvan.Text);
                cmd.Parameters.AddWithValue("@maas", txtMaas.Text);
                cmd.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.Text);
                cmd.Parameters.AddWithValue("@kangrubu", cmbKanGrubu.Text);
                cmd.Parameters.AddWithValue("@medenihal", cmbMedeniHal.Text);
                cmd.Parameters.AddWithValue("@isebaslama", dtpIseBaslama.Value);
                cmd.Parameters.AddWithValue("@dogumtarihi", dtpDogumTarihi.Value);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);
                cmd.Parameters.AddWithValue("@yetki", chkYetkili.Checked);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show(
                yeniKayit ? "Yeni kullanıcı eklendi" : "Kullanıcı güncellendi",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            yeniKayit = false;
        }
        string YeniKullaniciKoduUret()
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MAX(kodu) FROM kullanici",
                    con
                );

                con.Open();
                object sonuc = cmd.ExecuteScalar();

                if (sonuc == DBNull.Value || sonuc == null)
                    return "0001"; 

                int sayi = Convert.ToInt32(sonuc.ToString());
                sayi++;

                return sayi.ToString("0000"); // 0002, 0003...
            }
        }



        void Temizle()
        {
            foreach (Control c in this.Controls)//formdaki tüm kontroller
            {
                if (c is TextBox)
                    ((TextBox)c).Clear();
            }

            chkYetkili.Checked = false;
            cmbCinsiyet.SelectedIndex = -1;
            cmbMedeniHal.SelectedIndex = -1;
            cmbKanGrubu.SelectedIndex = -1;

            dtpIseBaslama.Value = DateTime.Today;
            dtpDogumTarihi.Value = DateTime.Today;
        }


        private void btnTemizle_Click(object sender, EventArgs e)
        {
            string mevcutKod = txtKodu.Text;

            Temizle();

            txtKodu.Text = mevcutKod;
        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSifre_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void txtAdres_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblAdres_Click(object sender, EventArgs e)
        {

        }

        private void chkYetkili_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbKanGrubu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblKan_Click(object sender, EventArgs e)
        {

        }

        private void cmbMedeniHal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblMedeni_Click(object sender, EventArgs e)
        {

        }

        private void cmbCinsiyet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void lblCinsiyet_Click(object sender, EventArgs e)
        {

        }

        private void dtpDogumTarihi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDogumTarihi_Click(object sender, EventArgs e)
        {

        }

        private void lblIseBaslama_Click(object sender, EventArgs e)
        {

        }

        private void txtMaas_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMaas_Click(object sender, EventArgs e)
        {

        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSoyad_Click(object sender, EventArgs e)
        {

        }

        private void lblAd_Click(object sender, EventArgs e)
        {

        }

        private void cmbUnvan_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblUnvan_Click(object sender, EventArgs e)
        {

        }

        private void txtTc_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnneAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCepTel_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCepTel_Click(object sender, EventArgs e)
        {

        }

        private void txtEvTel_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEvTel_Click(object sender, EventArgs e)
        {

        }

        private void lblAnneAd_Click(object sender, EventArgs e)
        {

        }

        private void txtBabaAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblBabaAd_Click(object sender, EventArgs e)
        {

        }

        private void txtDogumYeri_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDogumYeri_Click(object sender, EventArgs e)
        {

        }

        private void lblTc_Click(object sender, EventArgs e)
        {

        }

        private void txtKodu_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
