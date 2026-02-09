using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SOHATS
{
    public partial class PoliTanit : Form
    {
        bool yukleniyor = true;
        bool kayitVar = false;  

        public PoliTanit()
        {
            InitializeComponent();
        }

        private void txtAciklama_Click(object sender, EventArgs e)
        {

        }
        void Temizle()
        {
            cmbPoliklinik.Text = "";
            txtAciklama.Clear();
            chkDurum.Checked = false;
            pnlDetay.Visible = false;
            kayitVar = false;
        }
        void PoliklinikleriYukle()
        {
            yukleniyor = true;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT poliklinikadi FROM poliklinik",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPoliklinik.DataSource = dt;
                cmbPoliklinik.DisplayMember = "poliklinikadi";
                cmbPoliklinik.SelectedIndex = -1;//seçildikten sonra combobox temizlenir.
            }

            txtAciklama.Clear();
            chkDurum.Checked = false;
            pnlDetay.Visible = false;

            yukleniyor = false;
        }


        private void PoliTanit_Load(object sender, EventArgs e)
        {
            pnlDetay.Visible = false; //detay panelini gizler
            PoliklinikleriYukle();  
            Temizle();
        }
        private void cmbPoliklinik_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            PoliklinikGetir(cmbPoliklinik.Text, kayitYoksaSor: true);
        }

        void PoliklinikGetir(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT durum, aciklama FROM poliklinik WHERE poliklinikadi=@ad",
                    con
                );
                cmd.Parameters.AddWithValue("@ad", ad);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    chkDurum.Checked = dr["durum"].ToString() == "1";
                    txtAciklama.Text = dr["aciklama"].ToString();
                    kayitVar = true;
                    pnlDetay.Visible = true;
                }
                else
                {
                    pnlDetay.Visible = false;
                    kayitVar = false;
                }
            }
        }



        private void cmbPoliklinik_SelectionChangeCommitted(object sender, EventArgs e)
        {
            PoliklinikGetir(cmbPoliklinik.Text);//seçilen poliklinik getirilir.
        }





        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd;

                if (kayitVar)
                {
                    cmd = new SqlCommand(
                        "UPDATE poliklinik SET durum=@d, aciklama=@a WHERE poliklinikadi=@p",
                        con
                    );
                }
                else
                {
                    cmd = new SqlCommand(
                        "INSERT INTO poliklinik (poliklinikadi, durum, aciklama) VALUES (@p, @d, @a)",
                        con
                    );
                }

                cmd.Parameters.AddWithValue("@p", cmbPoliklinik.Text);
                cmd.Parameters.AddWithValue("@d", chkDurum.Checked ? "1" : "0");
                cmd.Parameters.AddWithValue("@a", txtAciklama.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("İşlem başarılı");
            Temizle();
        }


        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!kayitVar) return;

            DialogResult dr = MessageBox.Show(
                "Silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo
            );

            if (dr == DialogResult.No) return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM poliklinik WHERE poliklinikadi=@p",
                    con
                );

                cmd.Parameters.AddWithValue("@p", cmbPoliklinik.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Silindi");
            Temizle();
        }

        void PoliklinikGetir(string ad, bool kayitYoksaSor)
        {
            ad = (ad ?? "").Trim();
            if (ad == "")
                return;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT durum, aciklama FROM poliklinik WHERE poliklinikadi=@ad",
                    con
                );
                cmd.Parameters.AddWithValue("@ad", ad);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        chkDurum.Checked = dr["durum"].ToString() == "1";
                        txtAciklama.Text = dr["aciklama"].ToString();
                        kayitVar = true;
                        pnlDetay.Visible = true;
                        return;
                    }
                }
            }

            if (!kayitYoksaSor)
            {
                pnlDetay.Visible = false;
                kayitVar = false;
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Böyle bir poliklinik yok. Açmak ister misiniz?",
                "Kayıt Bulunamadı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                txtAciklama.Clear();
                chkDurum.Checked = true;
                kayitVar = false;
                pnlDetay.Visible = true;
                txtAciklama.Focus();
            }
            else
            {
                Temizle();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkDurum_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtAciklama_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
