using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class AnaForm : Form
    {
        public string Yetki { get; set; }
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
 
        }

        private void poliklinikTanitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PoliTanit frm = new PoliTanit();
            frm.MdiParent = this;   // buradaki mdiparent bu formun ana penceresi anlamına gelir.
            frm.Show();
        }

        private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void kullaniciTanitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KulTanit frm = new KulTanit();
            frm.MdiParent = this;   
            frm.Show();
        }

        private void hastaIslemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {

            foreach (Form f in this.MdiChildren)
            {
                if (f is HastaProcess)
                {
                    f.Activate();
                    return;
                }
            }

            HastaProcess frm = new HastaProcess();
            frm.MdiParent = this;  // bu formun zaten açık olduğunda kontrol kısmı yani açıksa bir daha açılmasın diye.
            frm.Show();
        }

        private void raporToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is Rapor)
                {
                    f.BringToFront();
                    f.Focus();
                    return;
                }
            }

            Rapor frm = new Rapor();
            frm.MdiParent = this;   
            frm.Show();
        }


    }
}
