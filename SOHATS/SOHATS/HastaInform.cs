using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class HastaInform : Form
    {
        public string DosyaNo { get; set; } //dışarıdan veri getirebilmek ve bu veriyi değiştirmeye yarar.
        public string TcKimlikNo { get; set; }

        public HastaInform()
        {
            InitializeComponent();
        }
        void CinsiyetYukle()
        {
            cmbCinsiyet.Items.Clear();
            cmbCinsiyet.Items.Add("BAY");
            cmbCinsiyet.Items.Add("BAYAN");
        }

        void KanGrubuYukle()
        {
            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(new string[]
            {
        "0 Rh+","0 Rh-",
        "A Rh+","A Rh-",
        "B Rh+","B Rh-",
        "AB Rh+","AB Rh-"
            });
        }

        void MedeniHalYukle()
        {
            cmbMedeniHal.Items.Clear();
            cmbMedeniHal.Items.Add("BEKAR");
            cmbMedeniHal.Items.Add("EVLİ");
        }

        private void HastayiGetir(string dosyaNo)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT 
                dosyano,
                tckimlikno,
                ad,
                soyad,
                dogumyeri,
                dogumtarihi,
                babaadi,
                anneadi,
                cinsiyet,
                kangrubu,
                medenihal,
                adres,
                tel,
                yakintel,
                kurumsicilno,
                kurumadi
            FROM hasta
            WHERE dosyano = @dosyano
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", dosyaNo);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        MessageBox.Show("Hasta bilgisi bulunamadı");
                        return;
                    }

                    txtDosyaNo.Text = dr["dosyano"].ToString();
                    txtTcKimlik.Text = dr["tckimlikno"].ToString();
                    txtAd.Text = dr["ad"].ToString();
                    txtSoyad.Text = dr["soyad"].ToString();
                    txtDogumYeri.Text = dr["dogumyeri"].ToString();
                    txtBabaAdi.Text = dr["babaadi"].ToString();
                    txtAnneAdi.Text = dr["anneadi"].ToString();
                    txtAdres.Text = dr["adres"].ToString();
                    txtTelefon.Text = dr["tel"].ToString();
                    txtYakinTel.Text = dr["yakintel"].ToString();
                    txtKurumSicilNo.Text = dr["kurumsicilno"].ToString();
                    txtKurumAdi.Text = dr["kurumadi"].ToString();

                    if (DateTime.TryParse(dr["dogumtarihi"]?.ToString(), out DateTime dt))
                        dtpDogumTarihi.Value = dt;

                    cmbCinsiyet.SelectedIndex =
                        cmbCinsiyet.FindStringExact(dr["cinsiyet"].ToString().Trim());

                    cmbKanGrubu.SelectedIndex =
                        cmbKanGrubu.FindStringExact(dr["kangrubu"].ToString().Trim());

                    cmbMedeniHal.SelectedIndex =
                        cmbMedeniHal.FindStringExact(dr["medenihal"].ToString().Trim());

                }
            }
        }

        private void HastaInform_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(DosyaNo))
                return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT *
            FROM hasta
            WHERE dosyano = @dosyano
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", DosyaNo);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    txtDosyaNo.Text = DosyaNo;
                    return;
                }

                txtDosyaNo.Text = dr["dosyano"].ToString();
                txtTcKimlik.Text = dr["tckimlikno"].ToString();
                txtAd.Text = dr["ad"].ToString();
                txtSoyad.Text = dr["soyad"].ToString();
            }
        }




        private void txtAdres_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDosyaNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblAd_Click(object sender, EventArgs e)
        {

        }

        private void txtDogumYeri_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDogumYeri_Click(object sender, EventArgs e)
        {

        }

        private void txtBabaAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblBabaAdi_Click(object sender, EventArgs e)
        {

        }

        private void lblDosyaNo_Click(object sender, EventArgs e)
        {

        }

        private void lblAnneAdi_Click(object sender, EventArgs e)
        {

        }

        private void lblAdres_Click(object sender, EventArgs e)
        {

        }

        private void txtAnneAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTelefon_Click(object sender, EventArgs e)
        {

        }

        private void txtKurumSicilNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblKurumSicil_Click(object sender, EventArgs e)
        {

        }

        private void txtKurumAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblKurumAdi_Click(object sender, EventArgs e)
        {

        }

        private void txtYakinTel_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblYakinTel_Click(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormTemizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                con.Open();

                SqlCommand kontrol = new SqlCommand(
                    "SELECT COUNT(*) FROM hasta WHERE dosyano = @dosyano",
                    con
                );
                kontrol.Parameters.AddWithValue("@dosyano", txtDosyaNo.Text);

                int varMi = (int)kontrol.ExecuteScalar();

                SqlCommand cmd;

                if (varMi == 0)
                {
                    cmd = new SqlCommand(@"
                INSERT INTO hasta
                (dosyano, tckimlikno, ad, soyad, kurumadi)
                VALUES
                (@dosyano, @tc, @ad, @soyad, @kurumadi)
            ", con);
                }
                else
                {
                    cmd = new SqlCommand(@"
                UPDATE hasta SET
                    tckimlikno = @tc,
                    ad = @ad,
                    soyad = @soyad,
                    kurumadi = @kurumadi
                WHERE dosyano = @dosyano
            ", con);
                }

                cmd.Parameters.AddWithValue("@dosyano", txtDosyaNo.Text);
                cmd.Parameters.AddWithValue("@tc", txtTcKimlik.Text);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@kurumadi", txtKurumAdi.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Hasta kaydedildi");
        }



        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosyaNo.Text))
            {
                MessageBox.Show("Dosya No boş");
                return;
            }

            DialogResult drs = MessageBox.Show(
                "Bu hasta KALICI olarak silinecek. Emin misiniz?",
                "UYARI",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (drs != DialogResult.Yes)
                return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM hasta WHERE dosyano = @dosyano",
                    con
                );

                cmd.Parameters.AddWithValue("@dosyano", txtDosyaNo.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Hasta silindi");

            FormTemizle();
        }
        void FormTemizle(Control parent = null)
        {
            if (parent == null) parent = this;

            foreach (Control c in parent.Controls)
            {
                if (c is TextBox tb) tb.Clear();
                else if (c is ComboBox cb) cb.SelectedIndex = -1;
                else if (c.HasChildren) FormTemizle(c);
            }

            dtpDogumTarihi.Value = DateTime.Today;
        }



        private void txtTcKimlik_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTcKimlik_Click(object sender, EventArgs e)
        {

        }

        private void lblSoyad_Click(object sender, EventArgs e)
        {

        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDogumTarihi_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblDogumTarihi_Click(object sender, EventArgs e)
        {

        }

        private void cmbCinsiyet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbKanGrubu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbMedeniHal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblCinsiyet_Click(object sender, EventArgs e)
        {

        }

        private void lblKanGrubu_Click(object sender, EventArgs e)
        {

        }

        private void lblMedeniHal_Click(object sender, EventArgs e)
        {

        }
    }
}
