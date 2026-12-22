using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormGirisCikis : Form
    {
        public FormGirisCikis()
        {
            InitializeComponent();

            KoseYuvarlat(formKarti, 14);
            KoseYuvarlat(listeKarti, 14);
            KoseYuvarlat(ekleButonu, 10);
            KoseYuvarlat(guncelleButonu, 10);
            KoseYuvarlat(silButonu, 10);

            TabloyuTasarla();

            turKutusu.Items.Clear();
            turKutusu.Items.Add("Giriş");
            turKutusu.Items.Add("Çıkış");
            turKutusu.SelectedIndex = 0;

            saatSecici.Format = DateTimePickerFormat.Time;
            saatSecici.ShowUpDown = true;

            this.Load += FormGirisCikis_Load;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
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

        private void FormGirisCikis_Load(object sender, EventArgs e)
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
                    SqlCommand komut = new SqlCommand("sp_GirisCikisListele", baglanti);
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
            dataGridView1.Columns["KayitID"].HeaderText = "Kayıt ID";
            dataGridView1.Columns["OgrenciID"].HeaderText = "Öğrenci ID";
            dataGridView1.Columns["Ad"].HeaderText = "Ad";
            dataGridView1.Columns["Soyad"].HeaderText = "Soyad";
            dataGridView1.Columns["Tarih"].HeaderText = "Tarih";
            dataGridView1.Columns["Tur"].HeaderText = "Tür";
            dataGridView1.Columns["Saat"].HeaderText = "Saat";
            dataGridView1.Columns["Aciklama"].HeaderText = "Açıklama";

            dataGridView1.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dataGridView1.Columns["Saat"].DefaultCellStyle.Format = "hh\\:mm";
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Tur" && e.Value != null)
            {
                if (e.Value.ToString() == "Giris")
                {
                    e.Value = "Giriş";
                }
                else if (e.Value.ToString() == "Cikis")
                {
                    e.Value = "Çıkış";
                }

                e.FormattingApplied = true;
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                return;
            }

            ogrenciKutusu.Text = dataGridView1.CurrentRow.Cells["OgrenciID"].Value.ToString();

            DateTime tarih;
            if (DateTime.TryParse(dataGridView1.CurrentRow.Cells["Tarih"].Value.ToString(), out tarih))
            {
                tarihSecici.Value = tarih;
            }

            turKutusu.SelectedIndex = (dataGridView1.CurrentRow.Cells["Tur"].Value.ToString() == "Giris") ? 0 : 1;

            object saatDegeri = dataGridView1.CurrentRow.Cells["Saat"].Value;
            if (saatDegeri != null && saatDegeri != DBNull.Value)
            {
                saatSecici.Value = DateTime.Today.Add((TimeSpan)saatDegeri);
            }

            aciklamaKutusu.Text = dataGridView1.CurrentRow.Cells["Aciklama"].Value.ToString();
        }

        private void ekleButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            int ogrenciID;
            if (!int.TryParse(ogrenciKutusu.Text.Trim(), out ogrenciID))
            {
                MessageBox.Show("Öğrenci ID sayı olmalıdır.");
                return;
            }

            if (aciklamaKutusu.Text.Trim().Length > 255)
            {
                MessageBox.Show("Açıklama en fazla 255 karakter olabilir.");
                return;
            }

            string tur = (turKutusu.SelectedIndex == 0) ? "Giris" : "Cikis";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GirisCikisEkle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    komut.Parameters.AddWithValue("@Tarih", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Tur", tur);
                    komut.Parameters.AddWithValue("@Saat", saatSecici.Value.TimeOfDay);
                    komut.Parameters.AddWithValue("@Aciklama", aciklamaKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt eklendi.");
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
                MessageBox.Show("Önce listeden bir kayıt seçin.");
                return;
            }

            int kayitID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["KayitID"].Value);

            int ogrenciID;
            if (!int.TryParse(ogrenciKutusu.Text.Trim(), out ogrenciID))
            {
                MessageBox.Show("Öğrenci ID sayı olmalıdır.");
                return;
            }

            if (aciklamaKutusu.Text.Trim().Length > 255)
            {
                MessageBox.Show("Açıklama en fazla 255 karakter olabilir.");
                return;
            }

            string tur = (turKutusu.SelectedIndex == 0) ? "Giris" : "Cikis";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GirisCikisGuncelle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KayitID", kayitID);
                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    komut.Parameters.AddWithValue("@Tarih", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Tur", tur);
                    komut.Parameters.AddWithValue("@Saat", saatSecici.Value.TimeOfDay);
                    komut.Parameters.AddWithValue("@Aciklama", aciklamaKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt güncellendi.");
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
                MessageBox.Show("Önce listeden bir kayıt seçin.");
                return;
            }

            int kayitID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["KayitID"].Value);

            DialogResult cevap = MessageBox.Show("Seçili kayıt silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GirisCikisSil", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KayitID", kayitID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt silindi.");
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme başarısız: " + HataMesaji.Cevir(hata));
            }
        }
    }
}