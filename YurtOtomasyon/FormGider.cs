using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormGider : Form
    {
        public FormGider()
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

        private void FormGider_Load(object sender, EventArgs e)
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
                    SqlCommand komut = new SqlCommand("sp_GiderListele", baglanti);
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
            dataGridView1.Columns["BlokID"].Visible = false;
            dataGridView1.Columns["PersonelID"].Visible = false;

            dataGridView1.Columns["GiderID"].HeaderText = "Gider ID";
            dataGridView1.Columns["BlokAdi"].HeaderText = "Blok";
            dataGridView1.Columns["PersonelAdi"].HeaderText = "Personel";
            dataGridView1.Columns["Tur"].HeaderText = "Tür";
            dataGridView1.Columns["Tutar"].HeaderText = "Tutar";
            dataGridView1.Columns["Tarih"].HeaderText = "Tarih";
            dataGridView1.Columns["Aciklama"].HeaderText = "Açıklama";

            dataGridView1.Columns["GiderID"].FillWeight = 10;
            dataGridView1.Columns["BlokAdi"].FillWeight = 11;
            dataGridView1.Columns["PersonelAdi"].FillWeight = 18;
            dataGridView1.Columns["Tur"].FillWeight = 14;
            dataGridView1.Columns["Tutar"].FillWeight = 13;
            dataGridView1.Columns["Tarih"].FillWeight = 13;
            dataGridView1.Columns["Aciklama"].FillWeight = 21;

            DataGridViewColumn tutarKolonu = dataGridView1.Columns["Tutar"];
            tutarKolonu.DefaultCellStyle.Format = "N2";
            tutarKolonu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            tutarKolonu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                return;
            }

            object blokDegeri = dataGridView1.CurrentRow.Cells["BlokID"].Value;
            blokKutusu.Text = (blokDegeri == DBNull.Value) ? "" : blokDegeri.ToString();

            object personelDegeri = dataGridView1.CurrentRow.Cells["PersonelID"].Value;
            personelKutusu.Text = (personelDegeri == DBNull.Value) ? "" : personelDegeri.ToString();

            turKutusu.Text = dataGridView1.CurrentRow.Cells["Tur"].Value.ToString();
            tutarKutusu.Text = dataGridView1.CurrentRow.Cells["Tutar"].Value.ToString();

            DateTime tarih;
            if (DateTime.TryParse(dataGridView1.CurrentRow.Cells["Tarih"].Value.ToString(), out tarih))
            {
                tarihSecici.Value = tarih;
            }

            aciklamaKutusu.Text = dataGridView1.CurrentRow.Cells["Aciklama"].Value.ToString();
        }

        private bool BilgileriHazirla(out object blokDegeri, out object personelDegeri, out decimal tutar)
        {
            blokDegeri = DBNull.Value;
            personelDegeri = DBNull.Value;
            tutar = 0;

            if (turKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Tür boş bırakılamaz.");
                return false;
            }

            if (turKutusu.Text.Trim().Length > 30)
            {
                MessageBox.Show("Tür en fazla 30 karakter olabilir.");
                return false;
            }

            if (aciklamaKutusu.Text.Trim().Length > 200)
            {
                MessageBox.Show("Açıklama en fazla 200 karakter olabilir.");
                return false;
            }

            string tutarMetni = tutarKutusu.Text.Trim().Replace(",", ".");
            if (!decimal.TryParse(tutarMetni, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tutar))
            {
                MessageBox.Show("Tutar sayı olmalıdır.");
                return false;
            }

            if (tutar < 0)
            {
                MessageBox.Show("Tutar negatif olamaz.");
                return false;
            }

            if (blokKutusu.Text.Trim() != "")
            {
                int blokID;
                if (!int.TryParse(blokKutusu.Text.Trim(), out blokID))
                {
                    MessageBox.Show("Blok ID sayı olmalıdır. Boş bırakabilirsiniz.");
                    return false;
                }
                blokDegeri = blokID;
            }

            if (personelKutusu.Text.Trim() != "")
            {
                int personelID;
                if (!int.TryParse(personelKutusu.Text.Trim(), out personelID))
                {
                    MessageBox.Show("Personel ID sayı olmalıdır. Boş bırakabilirsiniz.");
                    return false;
                }
                personelDegeri = personelID;
            }

            return true;
        }

        private void ekleButonu_Click(object sender, EventArgs e)
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            object blokDegeri;
            object personelDegeri;
            decimal tutar;

            if (!BilgileriHazirla(out blokDegeri, out personelDegeri, out tutar))
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GiderEkle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@BlokID", blokDegeri);
                    komut.Parameters.AddWithValue("@PersonelID", personelDegeri);
                    komut.Parameters.AddWithValue("@Tur", turKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Tutar", tutar);
                    komut.Parameters.AddWithValue("@Tarih", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Aciklama", aciklamaKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Gider eklendi.");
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
                MessageBox.Show("Önce listeden bir gider seçin.");
                return;
            }

            object blokDegeri;
            object personelDegeri;
            decimal tutar;

            if (!BilgileriHazirla(out blokDegeri, out personelDegeri, out tutar))
            {
                return;
            }

            int giderID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["GiderID"].Value);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GiderGuncelle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@GiderID", giderID);
                    komut.Parameters.AddWithValue("@BlokID", blokDegeri);
                    komut.Parameters.AddWithValue("@PersonelID", personelDegeri);
                    komut.Parameters.AddWithValue("@Tur", turKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@Tutar", tutar);
                    komut.Parameters.AddWithValue("@Tarih", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Aciklama", aciklamaKutusu.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Gider güncellendi.");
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
                MessageBox.Show("Önce listeden bir gider seçin.");
                return;
            }

            int giderID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["GiderID"].Value);

            DialogResult cevap = MessageBox.Show("Seçili gider silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_GiderSil", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@GiderID", giderID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Gider silindi.");
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme başarısız: " + HataMesaji.Cevir(hata));
            }
        }
    }
}
