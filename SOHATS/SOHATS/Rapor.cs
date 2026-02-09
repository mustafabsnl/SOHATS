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
using System.Drawing.Printing;

namespace SOHATS
{
    public partial class Rapor : Form
    {
        public Rapor()
        {
            InitializeComponent();
        }
        private string TaburcuFiltre()
        {
            if (rbTaburcuOlmus.Checked) return "1";
            if (rbTaburcuOlmamis.Checked) return "0";
            return ""; 
        }

        private void Rapor_Load(object sender, EventArgs e)
        {

        }
        private void btnSorgula_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dtpBaslangic.Value.Date;
            DateTime bitis = dtpBitis.Value.Date;

            string taburcuDurum = "Hepsi";

            if (rbTaburcuOlmus.Checked)
                taburcuDurum = "OLMUS";
            else if (rbTaburcuOlmamis.Checked)
                taburcuDurum = "OLMAMIS";

            using (SqlConnection con = Ayarlar.Baglanti())
            {
                string sql = @"
       SELECT 
    h.dosyano,
    h.ad,
    h.soyad,
    s.sevktarihi,
    s.poliklinik,
    k.ad AS dradi,
    k.soyad AS drsoyadi
FROM hasta h
INNER JOIN sevk s ON h.dosyano = s.dosyano
INNER JOIN kullanici k ON s.drkod = k.kodu
WHERE 
    CONVERT(date, s.sevktarihi, 104) BETWEEN @bas AND @bit

        ";

                if (taburcuDurum == "OLMUS")
                    sql += " AND s.taburcu IS NOT NULL";
                else if (taburcuDurum == "OLMAMIS")
                    sql += " AND s.taburcu IS NULL";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@bas", baslangic);
                da.SelectCommand.Parameters.AddWithValue("@bit", bitis);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRapor.DataSource = dt;
            }
        }
        List<DataGridViewRow> yazdirilacakSatirlar;
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (yazdirilacakSatirlar == null || yazdirilacakSatirlar.Count == 0)
                return;

            int x = 40;
            int y = 40;
            int rowHeight = 25;

            Font titleFont = new Font("Arial", 14, FontStyle.Bold);
            Font headerFont = new Font("Arial", 9, FontStyle.Bold);
            Font cellFont = new Font("Arial", 9);
            Pen pen = Pens.Black;

            e.Graphics.DrawString("Hasta Rapor Listesi", titleFont, Brushes.Black, x, y);
            y += 30;

            e.Graphics.DrawString(
                $"Tarih Aralığı: {dtpBaslangic.Text} - {dtpBitis.Text}",
                cellFont,
                Brushes.Black,
                x,
                y
            );

            y += 25;

            int tmpX = x;
            foreach (DataGridViewColumn col in dgvRapor.Columns)
            {
                if (!col.Visible) continue;

                e.Graphics.DrawRectangle(pen, tmpX, y, col.Width, rowHeight);
                e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, tmpX + 3, y + 5);
                tmpX += col.Width;
            }

            y += rowHeight;

            foreach (DataGridViewRow row in yazdirilacakSatirlar)
            {
                tmpX = x;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (!cell.OwningColumn.Visible) continue;

                    e.Graphics.DrawRectangle(
                        pen,
                        tmpX,
                        y,
                        cell.OwningColumn.Width,
                        rowHeight
                    );

                    e.Graphics.DrawString(
                        cell.Value?.ToString(),
                        cellFont,
                        Brushes.Black,
                        tmpX + 3,
                        y + 5
                    );

                    tmpX += cell.OwningColumn.Width;
                }

                y += rowHeight;

                if (y > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;

            rbHepsi.Checked = true;

            dgvRapor.DataSource = null;
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Yazdırılacak veri yok");
                return;
            }

            yazdirilacakSatirlar = new List<DataGridViewRow>();

            if (dgvRapor.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvRapor.SelectedRows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvRapor.Rows)
                {
                    if (!row.IsNewRow)
                        yazdirilacakSatirlar.Add(row);
                }
            }

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.PrintPreviewControl.Zoom = 0.7;
            printPreviewDialog1.PrintPreviewControl.AutoZoom = false;

            printPreviewDialog1.ShowDialog();
        }



        private void dgvRapor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


    }
}
