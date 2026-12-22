using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace YurtOtomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            KoseYuvarlat(bilgiKarti, 14);
            KoseYuvarlat(listeKarti, 14);
            KoseYuvarlat(button1, 10);
            KoseYuvarlat(button2, 10);
            KoseYuvarlat(ekleButonu, 10);
            KoseYuvarlat(guncelleButonu, 10);
            KoseYuvarlat(silButonu, 10);
            KoseYuvarlat(odemeButonu, 10);
            KoseYuvarlat(raporlarButonu, 10);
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

        private void button1_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    MessageBox.Show("Bağlantı başarılı! Veritabanı: " + baglanti.Database);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bağlantı hatası: " + HataMesaji.Cevir(hata));
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OgrenciListele", baglanti);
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
                MessageBox.Show("Liste yüklenemedi: " + HataMesaji.Cevir(hata));
            }
        }

        private void TabloyuDuzenle()
        {
            dataGridView1.Columns["OgrenciID"].Visible = false;

            dataGridView1.Columns["Ad"].FillWeight = 11;
            dataGridView1.Columns["Soyad"].FillWeight = 13;
            dataGridView1.Columns["TC"].FillWeight = 14;
            dataGridView1.Columns["Telefon"].FillWeight = 15;
            dataGridView1.Columns["BolumID"].FillWeight = 10;
            dataGridView1.Columns["BolumAdi"].FillWeight = 21;
            dataGridView1.Columns["OdaID"].FillWeight = 8;
            dataGridView1.Columns["OdaNo"].FillWeight = 8;

            dataGridView1.Columns["BolumID"].HeaderText = "Bölüm ID";
            dataGridView1.Columns["BolumAdi"].HeaderText = "Bölüm Adı";
            dataGridView1.Columns["OdaID"].HeaderText = "Oda ID";
            dataGridView1.Columns["OdaNo"].HeaderText = "Oda No";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ekleButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            int bolumID;
            int odaID;

            if (!int.TryParse(bolumKutusu.Text, out bolumID) || !int.TryParse(odaKutusu.Text, out odaID))
            {
                MessageBox.Show("Bölüm ID ve Oda ID sayı olmalıdır.");
                return;
            }

            if (adKutusu.Text.Trim() == "" || soyadKutusu.Text.Trim() == "" || tcKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Ad, Soyad ve TC boş bırakılamaz.");
                return;
            }

            if (!TcGecerliMi())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OgrenciEkle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@Ad", adKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", soyadKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@TC", tcKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Telefon", telefonKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@BolumID", bolumID);
                    komut.Parameters.AddWithValue("@OdaID", odaID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci eklendi.");
                button2.PerformClick();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ekleme başarısız: " + HataMesaji.Cevir(hata));
            }
        }

        private void guncelleButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce listeden bir öğrenci seçin.");
                return;
            }

            int ogrenciID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OgrenciID"].Value);

            int bolumID;
            int odaID;

            if (!int.TryParse(bolumKutusu.Text, out bolumID) || !int.TryParse(odaKutusu.Text, out odaID))
            {
                MessageBox.Show("Bölüm ID ve Oda ID sayı olmalıdır.");
                return;
            }

            if (adKutusu.Text.Trim() == "" || soyadKutusu.Text.Trim() == "" || tcKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Ad, Soyad ve TC boş bırakılamaz.");
                return;
            }

            if (!TcGecerliMi())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OgrenciGuncelle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    komut.Parameters.AddWithValue("@Ad", adKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", soyadKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@TC", tcKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Telefon", telefonKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@BolumID", bolumID);
                    komut.Parameters.AddWithValue("@OdaID", odaID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci güncellendi.");
                button2.PerformClick();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Güncelleme başarısız: " + HataMesaji.Cevir(hata));
            }
        }

        private void silButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Önce listeden bir öğrenci seçin.");
                return;
            }

            int ogrenciID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OgrenciID"].Value);
            string adSoyad = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString() + " " + dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(adSoyad + " silinsin mi? Ödemeleri de silinir.", "Onay", MessageBoxButtons.YesNo);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OgrenciSil", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci silindi.");
                button2.PerformClick();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme başarısız: " + HataMesaji.Cevir(hata));
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                return;
            }

            adKutusu.Text = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString();
            soyadKutusu.Text = dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();
            tcKutusu.Text = dataGridView1.CurrentRow.Cells["TC"].Value.ToString();
            telefonKutusu.Text = dataGridView1.CurrentRow.Cells["Telefon"].Value.ToString();
            bolumKutusu.Text = dataGridView1.CurrentRow.Cells["BolumID"].Value.ToString();
            odaKutusu.Text = dataGridView1.CurrentRow.Cells["OdaID"].Value.ToString();
        }

        private bool TcGecerliMi()
        {
            string tc = tcKutusu.Text.Trim();

            if (tc.Length != 11 || !tc.All(char.IsDigit))
            {
                MessageBox.Show("TC kimlik numarası 11 rakam olmalıdır.");
                return false;
            }

            return true;
        }

        private void odemeButonu_Click(object sender, EventArgs e)
        {
            new FormOdeme().ShowDialog();
        }

        private void raporlarButonu_Click(object sender, EventArgs e)
        {
            new FormRaporlar().ShowDialog();
        }
    }
    }
    






