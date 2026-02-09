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
    public partial class KulTanit : Form
    {
        public KulTanit()
        {
            InitializeComponent();
        }
        bool yukleniyor = true;

        private void KulTanit_Load(object sender, EventArgs e)
        {

            yukleniyor = true;

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT kodu FROM kullanici",
                    con
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKullaniciKodu.DataSource = dt;
                cmbKullaniciKodu.DisplayMember = "kodu";
                cmbKullaniciKodu.SelectedIndex = -1;
            }

            yukleniyor = false;
        }



        private void cmbKullaniciKodu_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (yukleniyor) return; 

            string kod = cmbKullaniciKodu.Text;

            foreach (Form f in this.MdiParent.MdiChildren)//tüm formları dolaşır ve başka kullanıcı formu açık varsa kapatır
            {
                if (f is Kullanici)
                {
                    f.Close();
                }
            }

            Kullanici frm = new Kullanici(kod);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }



        private void btnYeni_Click(object sender, EventArgs e)
        {
            Kullanici frm = new Kullanici();//Seçilen kullanıcı koduyla form açılır
            frm.MdiParent = this.MdiParent;
            frm.Show();

            frm.YeniKayitModu();
        }

    }
}
