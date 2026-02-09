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
    public partial class DosyaBul : Form
    {
        public HastaProcess AnaForm;

        public DosyaBul()
        {
            InitializeComponent(); //formdaki tasarımda eklediğim buton vb. kısımları oluşturur ve yerleştirir.
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void DosyaBul_Load(object sender, EventArgs e) //form ekrana geldiğinde çalışan fonksiyon zaten load diyor.
        {
            dgvHastalar.AutoGenerateColumns = false;

            cmbAramaKriteri.Items.Clear();
            cmbAramaKriteri.Items.Add("TC Kimlik No");
            cmbAramaKriteri.Items.Add("Dosya No");
            cmbAramaKriteri.Items.Add("Hasta Adı");
            cmbAramaKriteri.Items.Add("Hasta Soyadı"); // combobax kutucuk içerikleri

            cmbAramaKriteri.SelectedIndex = 0; // form açıldığında ilk seçeneği seçer
        }


        private void btnAra_Click(object sender, EventArgs e)
        {
            if (cmbAramaKriteri.SelectedIndex == -1)
            {
                MessageBox.Show("Arama kriteri seçiniz");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                MessageBox.Show("Arama değeri giriniz");
                return;
            }

            string kolon = "";//sql sütun adı
            bool birebirArama = false; //aranan değerin bizzat mı aynı olacağına bakıyor.

            switch (cmbAramaKriteri.SelectedItem.ToString())
            {
                case "TC Kimlik No":
                    kolon = "tckimlikno";
                    birebirArama = true;  
                    break;

                case "Dosya No":
                    kolon = "dosyano";
                    birebirArama = true;  
                    break;

                case "Hasta Adı":
                    kolon = "ad";
                    break;

                case "Hasta Soyadı":
                    kolon = "soyad";
                    break;
            }

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                string sql;

                if (birebirArama)
                {
                    sql = $@"
                SELECT
                    tckimlikno,
                    dosyano,
                    ad,
                    soyad,
                    dogumyeri
                FROM hasta
                WHERE {kolon} = @deger
            ";
                }
                else
                {
                    sql = $@"
                SELECT
                    tckimlikno,
                    dosyano,
                    ad,
                    soyad,
                    dogumyeri
                FROM hasta
                WHERE {kolon} LIKE @deger
            ";
                }

                SqlDataAdapter da = new SqlDataAdapter(sql, con); // bu kısım komple hocanın derste anlattığı kısım veri çekmek için komut yazıp çalıştırıyoruz kısaca.

                da.SelectCommand.Parameters.AddWithValue(
                    "@deger",
                    birebirArama
                        ? txtArama.Text.Trim()
                        : "%" + txtArama.Text.Trim() + "%"
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Kayıt bulunamadı");
                    dgvHastalar.DataSource = null;
                    return;
                }

                dgvHastalar.DataSource = dt;
            }
        }



        private void cmbAramaKriteri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            
        }


        private void lblKriter_Click(object sender, EventArgs e)
        {

        }

        private void dgvHastalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string dosyaNo = dgvHastalar.Rows[e.RowIndex]
                                .Cells["dosyano"].Value.ToString();

            if (this.MdiParent == null)
            {
                MessageBox.Show("DosyaBul MDI içinde açılmamış!");
                return;
            }

            // 🔍 Açık HastaProcess'i bul
            foreach (Form f in this.MdiParent.MdiChildren)
            {
                if (f is HastaProcess hp)
                {
                    hp.BringToFront();
                    hp.SetDosyaNo(dosyaNo);   // 🔥 HER ŞEY BURADA
                    this.Close();
                    return;
                }
            }

            MessageBox.Show("Açık HastaProcess bulunamadı");
        }




    }
}
