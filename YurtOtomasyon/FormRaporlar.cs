using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormRaporlar : Form
    {
        public FormRaporlar()
        {
            InitializeComponent();

            KoseYuvarlat(raporKarti, 14);
            KoseYuvarlat(sonucKarti, 14);
            KoseYuvarlat(encokBorcluButonu, 10);
            KoseYuvarlat(borcluListeButonu, 10);
            KoseYuvarlat(odaDolulukButonu, 10);
            KoseYuvarlat(bosOdalarButonu, 10);
            KoseYuvarlat(fiyatLogButonu, 10);
            KoseYuvarlat(donemTahsilatButonu, 10);
        }

        private void KoseYuvarlat(Control kontrol, int yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            int cap = yaricap * 2;

            yol.AddArc(0, 0, cap, cap, 180, 90);
            yol.AddArc(kontrol.Width - cap, 0, cap, cap, 270, 90);
            yol.AddArc(kontrol.Width - cap, kontrol.Height - cap, cap, cap, 0, 90);
            yol.AddArc(0, kontrol.Height - cap, cap, cap, 90, 90);
            yol.CloseFigure();

            kontrol.Region = new Region(yol);
        }

        private void RaporuListele(string prosedurAdi)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand(prosedurAdi, baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);

                    dataGridView1.DataSource = tablo;
                    TabloyuDuzenle();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Rapor yüklenemedi: " + HataMesaji.Cevir(hata));
            }
        }

        private void TabloyuDuzenle()
        {
            dataGridView1.ClearSelection();

            string[] paraKolonlari = { "ToplamBorc", "EskiTutar", "YeniTutar", "ToplamTahsilat" };

            foreach (string kolonAdi in paraKolonlari)
            {
                if (dataGridView1.Columns[kolonAdi] != null)
                {
                    DataGridViewColumn kolon = dataGridView1.Columns[kolonAdi];
                    kolon.DefaultCellStyle.Format = "N2";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            if (dataGridView1.Columns["ToplamBorc"] != null)
            {
                dataGridView1.Columns["ToplamBorc"].HeaderText = "Toplam Borç";
            }
        }

        private void encokBorcluButonu_Click(object sender, EventArgs e)
        {
            RaporuListele("sp_EnCokBorcluOgrenci");
        }

        private void borcluListeButonu_Click(object sender, EventArgs e)
        {
            RaporuListele("sp_BorcluOgrenciListele");
        }

        private void odaDolulukButonu_Click(object sender, EventArgs e)
        {
            RaporuListele("sp_OdaDolulukListele");
        }

        private void bosOdalarButonu_Click(object sender, EventArgs e)
        {
            RaporuListele("sp_BosOdalarListele");
        }

        private void fiyatLogButonu_Click(object sender, EventArgs e)
        {
            RaporuListele("sp_FiyatLogListele");
        }

        private void donemTahsilatButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            if (donemKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Dönem boş bırakılamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_DonemTahsilat", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@Donem", donemKutusu.Text.Trim());

                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);

                    dataGridView1.DataSource = tablo;
                    TabloyuDuzenle();

                    if (tablo.Rows.Count == 0)
                    {
                        MessageBox.Show("Bu dönem için ödenmiş ödeme bulunamadı.");
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Rapor yüklenemedi: " + HataMesaji.Cevir(hata));
            }
        }
    }
}
