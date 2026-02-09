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
    public partial class HastaProcess : Form
    {
        private List<DataGridViewRow> yazdirilacakSatirlar;
        public HastaProcess()
        {
            InitializeComponent();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void HastaProcess_Load(object sender, EventArgs e)
        {
            dgvIslemler.AutoGenerateColumns = false;
            PoliklinikleriYukle();
            YapilanIslemleriYukle();
            DoktorlariYukle();
            printDialog1.AllowSomePages = true;
            printDialog1.AllowSelection = true;
            printDialog1.UseEXDialog = true;
        }

        private void btnHastaBilgileri_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosyaNo.Text))
            {
                MessageBox.Show("Önce dosya numarası oluşturulmalı");
                return;
            }

            HastaInform frm = new HastaInform();
            frm.DosyaNo = txtDosyaNo.Text;   
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }



        private void btnYazdir_Click(object sender, EventArgs e)
        {
            if (dgvIslemler.Rows.Count == 0)
            {
                MessageBox.Show("Yazdırılacak kayıt yok");
                return;
            }

            // 🔥 BURASI KRİTİK
            yazdirilacakSatirlar = new List<DataGridViewRow>();

            if (dgvIslemler.SelectedRows.Count > 0)//seçili satır varsa giriyor içeriye
            {
                foreach (DataGridViewRow row in dgvIslemler.SelectedRows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);//boş olmayan satırları alır ve dolaşır.
                }
            }
            else//seçili satır yoksa tümünü dolaşır.
            {
                foreach (DataGridViewRow row in dgvIslemler.Rows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);
                }
            }

            printDialog1.Document = printDocument1;

            if (printDialog1.ShowDialog() == DialogResult.OK) // kullanıcı kontrol panelinden onaylanmış mı ona bakılır onaylıysa yazdır.
            {
                printDocument1.Print();
            }
        }





        private void btnTaburcu_Click(object sender, EventArgs e)
        {

        }

        private void btnSecSil_Click(object sender, EventArgs e)
        {
            if (dgvIslemler.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kayıt seçiniz");
                return;
            }

            if (MessageBox.Show(
                "Seçilen işlem silinsin mi?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.No)
                return;//buradaki return ile hayır derse başa döndürüyorum foksiyonu

            string dosyaNo = txtDosyaNo.Text.Trim();
            int sira = Convert.ToInt32(
                dgvIslemler.CurrentRow.Cells["sira"].Value
            );

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            DELETE FROM sevk
            WHERE dosyano = @dosyano
              AND sira = @sira
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", dosyaNo);
                cmd.Parameters.AddWithValue("@sira", sira.ToString()); 

                con.Open();
                int etkilenen = cmd.ExecuteNonQuery(); // UPDATE/DELETE gibi işlemlerde kullanılır hoca derste anlattı

                if (etkilenen == 0)
                    MessageBox.Show("Silme başarısız (eşleşen kayıt bulunamadı)");
            }

            IslemleriGetir(dosyaNo);
            ToplamTutariHesapla();
        }




        private void btnYeni_Click(object sender, EventArgs e)
        {
            int yeniDosyaNo = YeniDosyaNoGetir();

            txtDosyaNo.Text = yeniDosyaNo.ToString().PadLeft(4, '0');

            txtHastaAdi.Clear();
            txtHastaSoyadi.Clear();
            txtKurumAdi.Clear();

            dgvIslemler.DataSource = null;
            dgvIslemler.Rows.Clear();

            dtpSevkTarihi.Value = DateTime.Today;
        }



        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvIslemler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (
                cmbPoliklinik.SelectedIndex == -1 ||
                cmbYapilanIslem.SelectedIndex == -1 ||
                cmbDoktor.SelectedIndex == -1 ||
                nudMiktar.Value <= 0 ||
                string.IsNullOrWhiteSpace(txtBirimFiyat.Text)
            )
            {
                MessageBox.Show("Lütfen gerekli alanları doldurun");
                return;
            }

            string dosyaNo = txtDosyaNo.Text.Trim().PadLeft(4, '0');
            txtDosyaNo.Text = dosyaNo;

            string sevkTarihiStr = dtpSevkTarihi.Value.ToString("dd.MM.yyyy");

            int siraNo = YeniSiraNoGetir(dosyaNo, sevkTarihiStr);
            txtSiraNo.Text = siraNo.ToString();

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO sevk
            (sevktarihi, dosyano, poliklinik, saat, yapilanislem, drkod, miktar, birimfiyat, sira)
            VALUES
            (@sevktarihi, @dosyano, @poliklinik, @saat, @yapilanislem, @drkod, @miktar, @birimfiyat, @sira)
        ", con);

                cmd.Parameters.AddWithValue("@sevktarihi", sevkTarihiStr);
                cmd.Parameters.AddWithValue("@dosyano", dosyaNo);
                cmd.Parameters.AddWithValue("@poliklinik", cmbPoliklinik.Text);
                cmd.Parameters.AddWithValue("@saat", DateTime.Now.ToString("HHmm"));
                cmd.Parameters.AddWithValue("@yapilanislem", cmbYapilanIslem.Text);
                cmd.Parameters.AddWithValue("@drkod", cmbDoktor.Text);
                cmd.Parameters.AddWithValue("@miktar", nudMiktar.Value.ToString());
                cmd.Parameters.AddWithValue("@birimfiyat", txtBirimFiyat.Text);
                cmd.Parameters.AddWithValue("@sira", siraNo.ToString());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Kaydettikten sonra grid'i güncelle
            IslemleriGetir(dosyaNo);

            // Sonraki ekleme için sıra no'yu hemen bir arttırıp ekranda göster
            txtSiraNo.Text = YeniSiraNoGetir(dosyaNo, sevkTarihiStr).ToString();

            IslemleriGetir(dosyaNo);
            ToplamTutariHesapla();

        }



        private void txtBirimFiyat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSiraNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void nudMiktar_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void cmbYapilanIslem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosyaNo.Text)) return;

            string dosyaNo = txtDosyaNo.Text.Trim();
            string sevkTarihiStr = dtpSevkTarihi.Value.ToString("dd.MM.yyyy");

            txtSiraNo.Text = YeniSiraNoGetir(dosyaNo, sevkTarihiStr).ToString();

        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnBaskiOnizleme_Click(object sender, EventArgs e)
        {
            if (dgvIslemler.Rows.Count == 0)
            {
                MessageBox.Show("Yazdırılacak kayıt yok");
                return;
            }

            yazdirilacakSatirlar = new List<DataGridViewRow>();

            if (dgvIslemler.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvIslemler.SelectedRows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvIslemler.Rows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);
                }
            }

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.PrintPreviewControl.Zoom = 0.5;
            printPreviewDialog1.PrintPreviewControl.AutoZoom = false;

            printPreviewDialog1.ShowDialog();
        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtHastaSoyadi_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtKurumAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtHastaAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
                return;

            string dosyaNo = txtDosyaNo.Text.Trim();
            string sevkTarihi = comboBox1.SelectedValue.ToString();

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT
                poliklinik,
                sira,
                saat,
                yapilanislem,
                drkod,
                miktar,
                birimfiyat
            FROM sevk
            WHERE dosyano = @dosyano
              AND sevktarihi = @sevktarihi
        ", con);

                da.SelectCommand.Parameters.AddWithValue("@dosyano", dosyaNo);
                da.SelectCommand.Parameters.AddWithValue("@sevktarihi", sevkTarihi);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvIslemler.DataSource = dt;
            }
        }



        private void btnOncekiIslemler_Click(object sender, EventArgs e)
        {
            comboBox1.DataSource = null; //combobox'daki veri kaynağını temizler
            comboBox1.Items.Clear();//buda içini temizler

            string dosyaNo = txtDosyaNo.Text.Trim().PadLeft(4, '0');
            txtDosyaNo.Text = dosyaNo;

            if (dosyaNo == "")
            {
                MessageBox.Show("Dosya No giriniz");
                return;
            }

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT DISTINCT sevktarihi
            FROM sevk
            WHERE dosyano = @dosyano
            ORDER BY sevktarihi DESC
        ", con);

                da.SelectCommand.Parameters.AddWithValue("@dosyano", dosyaNo);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Önceki işlem bulunamadı");
                    return;
                }

                comboBox1.DisplayMember = "sevktarihi";
                comboBox1.ValueMember = "sevktarihi";
                comboBox1.DataSource = dt;
            }
        }




        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dtpSevkTarihi_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void HastaBilgiTemizle()
        {
            txtHastaAdi.Clear();
            txtHastaSoyadi.Clear();
            txtKurumAdi.Clear();
        }

        private void IslemGridTemizle()
        {
            dgvIslemler.DataSource = null;
            dgvIslemler.Rows.Clear();
        }

        private void HastayiGetir(string dosyaNo)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT ad, soyad, kurumadi
            FROM hasta
            WHERE CAST(dosyano AS int) = @dosyano
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", Convert.ToInt32(dosyaNo));

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        HastaBilgiTemizle();
                        IslemGridTemizle();
                        MessageBox.Show("Kayıt yok!");
                        return;
                    }

                    txtHastaAdi.Text = dr["ad"].ToString();
                    txtHastaSoyadi.Text = dr["soyad"].ToString();
                    txtKurumAdi.Text = dr["kurumadi"].ToString();
                }
            }
        }


        private void SevkTarihiniGetir(string dosyaNo)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT TOP 1 sevktarihi
            FROM sevk
            WHERE dosyano = @dosyano
            ORDER BY sevktarihi DESC
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", dosyaNo);

                con.Open();
                object sonuc = cmd.ExecuteScalar();

                if (sonuc != null && DateTime.TryParseExact(
        sonuc.ToString(),
        "dd.MM.yyyy",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out DateTime dt))
                {
                    dtpSevkTarihi.Value = dt;
                }
                else
                {
                    dtpSevkTarihi.Value = DateTime.Today;
                }

            }
        }

        private void IslemleriGetir(string dosyaNo)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                poliklinik,
                sira,
                saat,
                yapilanislem,
                drkod,
                miktar,
                birimfiyat
            FROM sevk
            WHERE dosyano = @dosyano
        ", con);

                da.SelectCommand.Parameters.AddWithValue("@dosyano", dosyaNo);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvIslemler.DataSource = null;
                dgvIslemler.AutoGenerateColumns = false;
                dgvIslemler.DataSource = dt;
            }
            ToplamTutariHesapla();
        }

        void ToplamTutariHesapla()
        {
            decimal toplam = 0;

            foreach (DataGridViewRow row in dgvIslemler.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["miktar"].Value == null ||
                    row.Cells["birimfiyat"].Value == null)
                    continue;

                // 🔹 miktar
                if (!decimal.TryParse(
                        row.Cells["miktar"].Value.ToString(),
                        out decimal miktar))
                    continue;

                // 🔹 birim fiyat (YTL, boşluk vs temizleniyor)
                string fiyatText = row.Cells["birimfiyat"].Value.ToString()
                                    .Replace("YTL", "")
                                    .Replace("TL", "")
                                    .Trim();

                if (!decimal.TryParse(
                        fiyatText,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.CurrentCulture,
                        out decimal birimFiyat))
                    continue;

                toplam += miktar * birimFiyat;
            }

            txtToplamTutar.Text = toplam.ToString("0.00") + " YTL";
        }


        int YeniDosyaNoGetir()
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(CAST(dosyano AS int)), 0) + 1 FROM hasta",
                    con
                );

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        private void btnBul_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosyaNo.Text))
            {
                DosyaBul frm = new DosyaBul();//hocanın dediği boşken bul a basınca açılması gereken pencereyi açar
                frm.MdiParent = this.MdiParent;
                frm.Show();
                return;
            }

            string dosyaNo = txtDosyaNo.Text.Trim();

            if (!int.TryParse(dosyaNo, out _))
            {
                MessageBox.Show("Dosya No sadece rakam olmalıdır");
                return;
            }

            dosyaNo = dosyaNo.PadLeft(4, '0');
            txtDosyaNo.Text = dosyaNo;

            HastayiGetir(dosyaNo);

            if (string.IsNullOrWhiteSpace(txtHastaAdi.Text) &&
                string.IsNullOrWhiteSpace(txtHastaSoyadi.Text))
                return;

            SevkTarihiniGetir(dosyaNo);
            IslemleriGetir(dosyaNo);
        }




        void PoliklinikleriYukle()
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT poliklinikadi FROM poliklinik WHERE durum = '0'",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPoliklinik.DataSource = dt;
                cmbPoliklinik.DisplayMember = "poliklinikadi";
                cmbPoliklinik.ValueMember = "poliklinikadi";
                cmbPoliklinik.SelectedIndex = -1;
            }
        }

        void YapilanIslemleriYukle()
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT islemadi FROM islem",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbYapilanIslem.DataSource = dt;
                cmbYapilanIslem.DisplayMember = "islemadi";
                cmbYapilanIslem.ValueMember = "islemadi";
                cmbYapilanIslem.SelectedIndex = -1;
            }
        }
        void DoktorlariYukle()
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT kodu FROM kullanici",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDoktor.DataSource = dt;
                cmbDoktor.DisplayMember = "kodu";
                cmbDoktor.ValueMember = "kodu";
                cmbDoktor.SelectedIndex = -1;
            }
        }
        int YeniSiraNoGetir(string dosyaNo, string sevkTarihiStr)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT ISNULL(MAX(CAST(sira AS int)), 0) + 1
            FROM sevk
            WHERE dosyano = @dosyano AND sevktarihi = @sevktarihi
        ", con);

                cmd.Parameters.AddWithValue("@dosyano", dosyaNo);
                cmd.Parameters.AddWithValue("@sevktarihi", sevkTarihiStr);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }






        private void txtDosyaNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int x = 50;
            int y = 40;
            int rowHeight = 25;

            Font titleFont = new Font("Arial", 14, FontStyle.Bold);
            Font headerFont = new Font("Arial", 9, FontStyle.Bold);
            Font cellFont = new Font("Arial", 9);
            Pen pen = Pens.Black;

            e.Graphics.DrawString(
                "Hasta Sevk İşlemleri",
                titleFont,
                Brushes.Black,
                x,
                y
            );

            y += 30;

            e.Graphics.DrawString($"Dosya No: {txtDosyaNo.Text}", cellFont, Brushes.Black, x, y);
            y += 15;
            e.Graphics.DrawString($"Hasta: {txtHastaAdi.Text} {txtHastaSoyadi.Text}", cellFont, Brushes.Black, x, y);
            y += 15;
            e.Graphics.DrawString($"Sevk Tarihi: {dtpSevkTarihi.Text}", cellFont, Brushes.Black, x, y);

            y += 30;

            foreach (DataGridViewColumn col in dgvIslemler.Columns)
            {
                if (!col.Visible) continue;//gizli kolonları yazdırmamaya yarar

                e.Graphics.DrawRectangle(pen, x, y, col.Width, rowHeight);
                e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, x + 3, y + 5);
                x += col.Width;
            }

            y += rowHeight;
            x = 50;

            foreach (var row in yazdirilacakSatirlar)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (!cell.OwningColumn.Visible) continue;

                    e.Graphics.DrawRectangle(pen, x, y, cell.OwningColumn.Width, rowHeight);
                    e.Graphics.DrawString(
                        cell.Value?.ToString(),
                        cellFont,
                        Brushes.Black,
                        x + 3,
                        y + 5
                    );
                    x += cell.OwningColumn.Width;
                }

                x = 50;
                y += rowHeight;
            }
        }

        public void SetDosyaNo(string dosyaNo)
        {
            txtDosyaNo.Text = dosyaNo;
            btnBul.PerformClick();
        }
    }
}
