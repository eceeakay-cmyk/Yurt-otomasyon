using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormOdeme : Form
    {
        public FormOdeme()
        {
            InitializeComponent();

            KoseYuvarlat(formKarti, 14);
            KoseYuvarlat(listeKarti, 14);
            KoseYuvarlat(ekleButonu, 10);
            KoseYuvarlat(guncelleButonu, 10);
            KoseYuvarlat(silButonu, 10);

            this.Load += FormOdeme_Load;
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

        private void FormOdeme_Load(object sender, EventArgs e)
        {
            durumKutusu.Items.Clear();
            durumKutusu.Items.Add("Ödendi");
            durumKutusu.Items.Add("Ödenmedi");
            durumKutusu.SelectedIndex = 1;

            ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OdemeListele", baglanti);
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
            dataGridView1.Columns["OdemeID"].HeaderText = "Ödeme ID";
            dataGridView1.Columns["OgrenciID"].HeaderText = "Öğrenci ID";
            dataGridView1.Columns["Donem"].HeaderText = "Dönem";
            dataGridView1.Columns["OdemeTarihi"].HeaderText = "Ödeme Tarihi";

            DataGridViewColumn tutarKolonu = dataGridView1.Columns["Tutar"];
            tutarKolonu.DefaultCellStyle.Format = "N2";
            tutarKolonu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            tutarKolonu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                if (e.Value.ToString() == "Odendi")
                {
                    e.Value = "Ödendi";
                }
                else if (e.Value.ToString() == "Odenmedi")
                {
                    e.Value = "Ödenmedi";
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
            tutarKutusu.Text = dataGridView1.CurrentRow.Cells["Tutar"].Value.ToString();
            donemKutusu.Text = dataGridView1.CurrentRow.Cells["Donem"].Value.ToString();

            DateTime tarih;
            if (DateTime.TryParse(dataGridView1.CurrentRow.Cells["OdemeTarihi"].Value.ToString(), out tarih))
            {
                tarihSecici.Value = tarih;
            }

            durumKutusu.SelectedIndex = (dataGridView1.CurrentRow.Cells["Durum"].Value.ToString() == "Odendi") ? 0 : 1;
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

            decimal tutar;
            string tutarMetni = tutarKutusu.Text.Trim().Replace(",", ".");
            if (!decimal.TryParse(tutarMetni, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tutar))
            {
                MessageBox.Show("Tutar sayı olmalıdır.");
                return;
            }

            if (tutar < 0)
            {
                MessageBox.Show("Tutar negatif olamaz.");
                return;
            }

            if (donemKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Dönem boş bırakılamaz.");
                return;
            }

            string durum = (durumKutusu.SelectedIndex == 0) ? "Odendi" : "Odenmedi";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OdemeEkle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    komut.Parameters.AddWithValue("@Tutar", tutar);
                    komut.Parameters.AddWithValue("@Donem", donemKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@OdemeTarihi", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Durum", durum);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme eklendi.");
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
                MessageBox.Show("Önce listeden bir ödeme seçin.");
                return;
            }

            int odemeID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OdemeID"].Value);

            int ogrenciID;
            if (!int.TryParse(ogrenciKutusu.Text.Trim(), out ogrenciID))
            {
                MessageBox.Show("Öğrenci ID sayı olmalıdır.");
                return;
            }

            decimal tutar;
            string tutarMetni = tutarKutusu.Text.Trim().Replace(",", ".");
            if (!decimal.TryParse(tutarMetni, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tutar))
            {
                MessageBox.Show("Tutar sayı olmalıdır.");
                return;
            }

            if (tutar < 0)
            {
                MessageBox.Show("Tutar negatif olamaz.");
                return;
            }

            if (donemKutusu.Text.Trim() == "")
            {
                MessageBox.Show("Dönem boş bırakılamaz.");
                return;
            }

            string durum = (durumKutusu.SelectedIndex == 0) ? "Odendi" : "Odenmedi";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OdemeGuncelle", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OdemeID", odemeID);
                    komut.Parameters.AddWithValue("@OgrenciID", ogrenciID);
                    komut.Parameters.AddWithValue("@Tutar", tutar);
                    komut.Parameters.AddWithValue("@Donem", donemKutusu.Text.Trim());
                    komut.Parameters.AddWithValue("@OdemeTarihi", tarihSecici.Value.Date);
                    komut.Parameters.AddWithValue("@Durum", durum);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme güncellendi. Tutar değiştiyse FiyatLog'a kayıt atıldı.");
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
                MessageBox.Show("Önce listeden bir ödeme seçin.");
                return;
            }

            int odemeID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OdemeID"].Value);

            DialogResult cevap = MessageBox.Show("Seçili ödeme silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_OdemeSil", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OdemeID", odemeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Ödeme silindi.");
                ListeyiYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme başarısız: " + HataMesaji.Cevir(hata));
            }
        }
    }
}