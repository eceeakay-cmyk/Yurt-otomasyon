using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormPersonel : Form
    {
        public FormPersonel()
        {
            InitializeComponent();

            KoseYuvarlat(formKarti, 14);
            KoseYuvarlat(listeKarti, 14);
            KoseYuvarlat(ekleButonu, 10);
            KoseYuvarlat(guncelleButonu, 10);
            KoseYuvarlat(silButonu, 10);

            TabloyuTasarla();

            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            ekleButonu.Click += ekleButonu_Click;
            guncelleButonu.Click += guncelleButonu_Click;
            silButonu.Click += silButonu_Click;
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

        private void TabloyuTasarla()
        {
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(226, 232, 240);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridView1.ColumnHeadersHeight = 36;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FormPersonel_Load(object sender, EventArgs e)
        {
            ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_PersonelListele", baglanti);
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
            dataGridView1.Columns["PersonelID"].HeaderText = "Personel ID";
            dataGridView1.Columns["Ad"].HeaderText = "Ad";
            dataGridView1.Columns["Soyad"].HeaderText = "Soyad";
            dataGridView1.Columns["Gorev"].HeaderText = "Görev";
            dataGridView1.Columns["Telefon"].HeaderText = "Telefon";

            dataGridView1.Columns["PersonelID"].FillWeight = 14;
            dataGridView1.Columns["Ad"].FillWeight = 21;
            dataGridView1.Columns["Soyad"].FillWeight = 21;
            dataGridView1.Columns["Gorev"].FillWeight = 24;
            dataGridView1.Columns["Telefon"].FillWeight = 20;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                return;
            }

            adKutusu.Text = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString();
            soyadKutusu.Text = dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();
            gorevKutusu.Text = dataGridView1.CurrentRow.Cells["Gorev"].Value.ToString();
            telefonKutusu.Text = dataGridView1.CurrentRow.Cells["Telefon"].Value.ToString();
        }

        private bool BilgilerGecerli()
        {
            if (adKutusu.Text.Trim() == "" || soyadKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Ad ve Soyad boş bırakılamaz.");
                return false;
            }

            if (adKutusu.Text.Trim().Length > 50 || soyadKutusu.Text.Trim().Length > 50 || gorevKutusu.Text.Trim().Length > 50)
            {
                MessageBox.Show("Ad, Soyad ve Görev en fazla 50 karakter olabilir.");
                return false;
            }

            if (telefonKutusu.Text.Trim().Length > 15)
            {
                MessageBox.Show("Telefon en fazla 15 karakter olabilir.");
                return false;
            }

            return true;
        }

        private void ekleButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            if (!BilgilerGecerli())
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_PersonelEkle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@Ad", adKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", soyadKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Gorev", gorevKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Telefon", telefonKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Personel eklendi.");
                ListeyiYukle();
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
                MessageBox.Show("Önce listeden bir personel seçin.");
                return;
            }

            if (!BilgilerGecerli())
            {
                return;
            }

            int personelID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PersonelID"].Value);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_PersonelGuncelle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@PersonelID", personelID);
                    komut.Parameters.AddWithValue("@Ad", adKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Soyad", soyadKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Gorev", gorevKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Telefon", telefonKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Personel güncellendi.");
                ListeyiYukle();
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
                MessageBox.Show("Önce listeden bir personel seçin.");
                return;
            }

            int personelID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PersonelID"].Value);
            string adSoyad = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString() + " " + dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(adSoyad + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_PersonelSil", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@PersonelID", personelID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Personel silindi.");
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme başarısız: " + HataMesaji.Cevir(hata));
            }
        }
    }
}
