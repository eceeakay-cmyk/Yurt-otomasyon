using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YurtOtomasyon
{
    public partial class FormPanel : Form
    {
        private readonly string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";
        private readonly Color koyuRenk = Color.FromArgb(15, 23, 42);
        private readonly Color maviRenk = Color.FromArgb(37, 99, 235);
        private readonly Color yesilRenk = Color.FromArgb(22, 163, 74);
        private readonly Color kirmiziRenk = Color.FromArgb(220, 38, 38);
        private readonly Color turuncuRenk = Color.FromArgb(245, 158, 11);
        private readonly Color griYazi = Color.FromArgb(100, 116, 139);

        private Label ogrenciDegeri;
        private Label ogrenciAltYazisi;
        private Label tahsilatDegeri;
        private Label tahsilatAltYazisi;
        private Label borcDegeri;
        private Label borcAltYazisi;
        private Label dolulukDegeri;
        private Label dolulukAltYazisi;
        private Label guncellemeEtiketi;
        private Label borcluSayisiEtiketi;
        private Label enCokBorcluAdi;
        private Label enCokBorcluTutari;
        private Label bosOdaDegeri;
        private Label bosOdaAltYazisi;
        private Label odemeDurumuDegeri;
        private Label odemeDurumuAltYazisi;
        private DataGridView borcluListesi;

        public FormPanel()
        {
            InitializeComponent();
            ArayuzuKur();
            this.Load += FormPanel_Load;
        }

        private void ArayuzuKur()
        {
            KenarCubuguOlustur();
            UstBaslikOlustur();
            OzetKartlariniOlustur();
            BorcluPaneliOlustur();
            BilgiKartlariniOlustur();
        }

        private void KenarCubuguOlustur()
        {
            Panel kenarCubugu = new Panel();
            kenarCubugu.BackColor = koyuRenk;
            kenarCubugu.Location = new Point(0, 0);
            kenarCubugu.Size = new Size(215, 720);
            this.Controls.Add(kenarCubugu);

            Panel logoKutusu = new Panel();
            logoKutusu.BackColor = maviRenk;
            logoKutusu.Location = new Point(20, 24);
            logoKutusu.Size = new Size(36, 36);
            KoseYuvarlat(logoKutusu, 10);
            kenarCubugu.Controls.Add(logoKutusu);

            Label logoHarf = new Label();
            logoHarf.Text = "Y";
            logoHarf.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            logoHarf.ForeColor = Color.White;
            logoHarf.BackColor = Color.Transparent;
            logoHarf.TextAlign = ContentAlignment.MiddleCenter;
            logoHarf.Dock = DockStyle.Fill;
            logoKutusu.Controls.Add(logoHarf);

            Label baslik = new Label();
            baslik.Text = "Yurt Otomasyonu";
            baslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            baslik.ForeColor = Color.White;
            baslik.BackColor = Color.Transparent;
            baslik.AutoSize = true;
            baslik.Location = new Point(66, 22);
            kenarCubugu.Controls.Add(baslik);

            Label altBaslik = new Label();
            altBaslik.Text = "Yönetim Paneli";
            altBaslik.Font = new Font("Segoe UI", 8.5F);
            altBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            altBaslik.BackColor = Color.Transparent;
            altBaslik.AutoSize = true;
            altBaslik.Location = new Point(67, 44);
            kenarCubugu.Controls.Add(altBaslik);

            Panel ayirici = new Panel();
            ayirici.BackColor = Color.FromArgb(30, 41, 59);
            ayirici.Location = new Point(20, 84);
            ayirici.Size = new Size(175, 1);
            kenarCubugu.Controls.Add(ayirici);

            Label menuBasligi = new Label();
            menuBasligi.Text = "MENÜ";
            menuBasligi.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            menuBasligi.ForeColor = Color.FromArgb(100, 116, 139);
            menuBasligi.BackColor = Color.Transparent;
            menuBasligi.AutoSize = true;
            menuBasligi.Location = new Point(22, 102);
            kenarCubugu.Controls.Add(menuBasligi);

            Button panelMenusu = MenuButonuOlustur("Gösterge Paneli", 126);
            panelMenusu.BackColor = maviRenk;
            panelMenusu.ForeColor = Color.White;
            panelMenusu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            panelMenusu.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            panelMenusu.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            panelMenusu.Click += panelMenusu_Click;
            kenarCubugu.Controls.Add(panelMenusu);

            Button ogrencilerMenusu = MenuButonuOlustur("Öğrenciler", 174);
            ogrencilerMenusu.Click += ogrencilerMenusu_Click;
            kenarCubugu.Controls.Add(ogrencilerMenusu);

            Button odemelerMenusu = MenuButonuOlustur("Ödemeler", 222);
            odemelerMenusu.Click += odemelerMenusu_Click;
            kenarCubugu.Controls.Add(odemelerMenusu);

            Button girisCikisMenusu = MenuButonuOlustur("Giriş - Çıkış", 270);
            girisCikisMenusu.Click += girisCikisMenusu_Click;
            kenarCubugu.Controls.Add(girisCikisMenusu);

            Button personelMenusu = MenuButonuOlustur("Personel", 318);
            personelMenusu.Click += personelMenusu_Click;
            kenarCubugu.Controls.Add(personelMenusu);

            Button giderlerMenusu = MenuButonuOlustur("Giderler", 366);
            giderlerMenusu.Click += giderlerMenusu_Click;
            kenarCubugu.Controls.Add(giderlerMenusu);

            Button raporlarMenusu = MenuButonuOlustur("Raporlar", 414);
            raporlarMenusu.Click += raporlarMenusu_Click;
            kenarCubugu.Controls.Add(raporlarMenusu);

            Panel altAyirici = new Panel();
            altAyirici.BackColor = Color.FromArgb(30, 41, 59);
            altAyirici.Location = new Point(20, 636);
            altAyirici.Size = new Size(175, 1);
            kenarCubugu.Controls.Add(altAyirici);

            Button cikisButonu = MenuButonuOlustur("Çıkış", 650);
            cikisButonu.ForeColor = Color.FromArgb(248, 113, 113);
            cikisButonu.Click += cikisButonu_Click;
            kenarCubugu.Controls.Add(cikisButonu);

            Label telifEtiketi = new Label();
            telifEtiketi.Text = "© 2026 Yurt Otomasyonu";
            telifEtiketi.Font = new Font("Segoe UI", 8F);
            telifEtiketi.ForeColor = Color.FromArgb(71, 85, 105);
            telifEtiketi.BackColor = Color.Transparent;
            telifEtiketi.AutoSize = true;
            telifEtiketi.Location = new Point(22, 696);
            kenarCubugu.Controls.Add(telifEtiketi);
        }

        private Button MenuButonuOlustur(string metin, int y)
        {
            Button buton = new Button();
            buton.Text = metin;
            buton.Location = new Point(14, y);
            buton.Size = new Size(187, 42);
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            buton.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            buton.BackColor = koyuRenk;
            buton.ForeColor = Color.FromArgb(203, 213, 225);
            buton.Font = new Font("Segoe UI", 10F);
            buton.TextAlign = ContentAlignment.MiddleLeft;
            buton.Padding = new Padding(14, 0, 0, 0);
            buton.Cursor = Cursors.Hand;
            buton.TabStop = false;
            KoseYuvarlat(buton, 8);
            return buton;
        }

        private void UstBaslikOlustur()
        {
            Label baslik = new Label();
            baslik.Text = "Gösterge Paneli";
            baslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            baslik.ForeColor = koyuRenk;
            baslik.BackColor = Color.Transparent;
            baslik.AutoSize = true;
            baslik.Location = new Point(235, 14);
            this.Controls.Add(baslik);

            Label altBaslik = new Label();
            altBaslik.Text = "Yurt Otomasyonu genel durum özeti";
            altBaslik.Font = new Font("Segoe UI", 9.5F);
            altBaslik.ForeColor = griYazi;
            altBaslik.BackColor = Color.Transparent;
            altBaslik.AutoSize = true;
            altBaslik.Location = new Point(238, 51);
            this.Controls.Add(altBaslik);

            guncellemeEtiketi = new Label();
            guncellemeEtiketi.Text = "Son güncelleme: —";
            guncellemeEtiketi.Font = new Font("Segoe UI", 8.5F);
            guncellemeEtiketi.ForeColor = griYazi;
            guncellemeEtiketi.BackColor = Color.Transparent;
            guncellemeEtiketi.TextAlign = ContentAlignment.MiddleRight;
            guncellemeEtiketi.Location = new Point(820, 28);
            guncellemeEtiketi.Size = new Size(240, 28);
            this.Controls.Add(guncellemeEtiketi);

            Button yenileButonu = new Button();
            yenileButonu.Text = "Yenile";
            yenileButonu.Location = new Point(1076, 24);
            yenileButonu.Size = new Size(104, 36);
            yenileButonu.FlatStyle = FlatStyle.Flat;
            yenileButonu.FlatAppearance.BorderSize = 0;
            yenileButonu.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            yenileButonu.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            yenileButonu.BackColor = maviRenk;
            yenileButonu.ForeColor = Color.White;
            yenileButonu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            yenileButonu.Cursor = Cursors.Hand;
            yenileButonu.Click += yenileButonu_Click;
            KoseYuvarlat(yenileButonu, 10);
            this.Controls.Add(yenileButonu);
        }

        private void OzetKartlariniOlustur()
        {
            KartOlustur(235, 86, 225, 104, "TOPLAM ÖĞRENCİ", maviRenk, 18F, out ogrenciDegeri, out ogrenciAltYazisi);
            KartOlustur(475, 86, 225, 104, "TAHSİL EDİLEN", yesilRenk, 18F, out tahsilatDegeri, out tahsilatAltYazisi);
            KartOlustur(715, 86, 225, 104, "BEKLEYEN BORÇ", kirmiziRenk, 18F, out borcDegeri, out borcAltYazisi);
            KartOlustur(955, 86, 225, 104, "ODA DOLULUĞU", turuncuRenk, 18F, out dolulukDegeri, out dolulukAltYazisi);
        }

        private void BilgiKartlariniOlustur()
        {
            KartOlustur(871, 206, 309, 154, "EN ÇOK BORÇLU", kirmiziRenk, 16F, out enCokBorcluAdi, out enCokBorcluTutari);
            KartOlustur(871, 376, 309, 154, "BOŞ ODALAR", Color.FromArgb(14, 165, 233), 16F, out bosOdaDegeri, out bosOdaAltYazisi);
            KartOlustur(871, 546, 309, 154, "ÖDEME DURUMU", yesilRenk, 16F, out odemeDurumuDegeri, out odemeDurumuAltYazisi);
        }

        private void KartOlustur(int x, int y, int genislik, int yukseklik, string baslik, Color renk, float degerBoyutu, out Label degerEtiketi, out Label altYaziEtiketi)
        {
            bool uzunKart = yukseklik >= 140;

            Panel kart = new Panel();
            kart.Location = new Point(x, y);
            kart.Size = new Size(genislik, yukseklik);
            kart.BackColor = Color.White;
            KoseYuvarlat(kart, 12);
            this.Controls.Add(kart);

            Panel renkCubugu = new Panel();
            renkCubugu.BackColor = renk;
            renkCubugu.Location = new Point(18, uzunKart ? 20 : 16);
            renkCubugu.Size = new Size(30, 4);
            KoseYuvarlat(renkCubugu, 2);
            kart.Controls.Add(renkCubugu);

            Label baslikEtiketi = new Label();
            baslikEtiketi.Text = baslik;
            baslikEtiketi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            baslikEtiketi.ForeColor = griYazi;
            baslikEtiketi.AutoSize = true;
            baslikEtiketi.Location = new Point(18, uzunKart ? 32 : 26);
            kart.Controls.Add(baslikEtiketi);

            degerEtiketi = new Label();
            degerEtiketi.Text = "—";
            degerEtiketi.Font = new Font("Segoe UI", degerBoyutu, FontStyle.Bold);
            degerEtiketi.ForeColor = renk;
            degerEtiketi.AutoSize = true;
            degerEtiketi.Location = new Point(16, uzunKart ? 58 : 44);
            kart.Controls.Add(degerEtiketi);

            altYaziEtiketi = new Label();
            altYaziEtiketi.Text = "Yükleniyor...";
            altYaziEtiketi.Font = new Font("Segoe UI", uzunKart ? 9F : 8.5F);
            altYaziEtiketi.ForeColor = Color.FromArgb(148, 163, 184);
            altYaziEtiketi.AutoSize = true;
            altYaziEtiketi.Location = new Point(18, uzunKart ? 102 : 80);
            kart.Controls.Add(altYaziEtiketi);
        }

        private void BorcluPaneliOlustur()
        {
            Panel panel = new Panel();
            panel.Location = new Point(235, 206);
            panel.Size = new Size(620, 494);
            panel.BackColor = Color.White;
            KoseYuvarlat(panel, 12);
            this.Controls.Add(panel);

            Label baslik = new Label();
            baslik.Text = "Borçlu Öğrenciler";
            baslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            baslik.ForeColor = koyuRenk;
            baslik.AutoSize = true;
            baslik.Location = new Point(18, 14);
            panel.Controls.Add(baslik);

            borcluSayisiEtiketi = new Label();
            borcluSayisiEtiketi.Text = "— öğrenci";
            borcluSayisiEtiketi.Font = new Font("Segoe UI", 8.5F);
            borcluSayisiEtiketi.ForeColor = griYazi;
            borcluSayisiEtiketi.TextAlign = ContentAlignment.MiddleRight;
            borcluSayisiEtiketi.Location = new Point(430, 16);
            borcluSayisiEtiketi.Size = new Size(172, 20);
            panel.Controls.Add(borcluSayisiEtiketi);

            borcluListesi = new DataGridView();
            borcluListesi.Location = new Point(14, 46);
            borcluListesi.Size = new Size(592, 432);
            TabloyuTasarla(borcluListesi);
            panel.Controls.Add(borcluListesi);
        }

        private void TabloyuTasarla(DataGridView tablo)
        {
            tablo.BackgroundColor = Color.White;
            tablo.BorderStyle = BorderStyle.None;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = Color.FromArgb(226, 232, 240);
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersHeight = 34;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.RowHeadersVisible = false;
            tablo.RowTemplate.Height = 28;
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            tablo.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            tablo.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.MultiSelect = false;
            tablo.ReadOnly = true;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.AllowUserToResizeRows = false;
            tablo.AllowUserToResizeColumns = false;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private void FormPanel_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private DataTable ProseduruCalistir(string prosedurAdi)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlCommand komut = new SqlCommand(prosedurAdi, baglanti);
                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        private void VerileriYukle()
        {
            try
            {
                DataTable ogrenciVerisi = ProseduruCalistir("sp_OgrenciListele");
                DataTable odemeVerisi = ProseduruCalistir("sp_OdemeListele");
                DataTable odaVerisi = ProseduruCalistir("sp_OdaDolulukListele");
                DataTable borcluVerisi = ProseduruCalistir("sp_BorcluOgrenciListele");
                DataTable enCokBorcluVerisi = ProseduruCalistir("sp_EnCokBorcluOgrenci");
                DataTable bosOdaVerisi = ProseduruCalistir("sp_BosOdalarListele");

                OzetKartlariniDoldur(ogrenciVerisi, odemeVerisi);
                OdemeDurumuKartiniDoldur(odemeVerisi);
                DolulukKartiniDoldur(odaVerisi);
                BorcluPaneliDoldur(borcluVerisi);
                BilgiKartlariniDoldur(enCokBorcluVerisi, bosOdaVerisi);

                guncellemeEtiketi.Text = "Son güncelleme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Panel verileri yüklenemedi: " + HataMesaji.Cevir(hata));
            }
        }

        private void OzetKartlariniDoldur(DataTable ogrenciVerisi, DataTable odemeVerisi)
        {
            int odendiAdet = 0;
            int odenmediAdet = 0;
            decimal odendiTutar = 0;
            decimal odenmediTutar = 0;

            foreach (DataRow satir in odemeVerisi.Rows)
            {
                decimal tutar = Convert.ToDecimal(satir["Tutar"]);

                if (satir["Durum"].ToString() == "Odendi")
                {
                    odendiAdet++;
                    odendiTutar += tutar;
                }
                else
                {
                    odenmediAdet++;
                    odenmediTutar += tutar;
                }
            }

            ogrenciDegeri.Text = ogrenciVerisi.Rows.Count.ToString();
            ogrenciAltYazisi.Text = "Kayıtlı öğrenci";

            tahsilatDegeri.Text = odendiTutar.ToString("N2") + " TL";
            tahsilatAltYazisi.Text = odendiAdet + " ödenmiş ödeme";

            borcDegeri.Text = odenmediTutar.ToString("N2") + " TL";
            borcAltYazisi.Text = odenmediAdet + " ödenmemiş ödeme";
        }

        private void DolulukKartiniDoldur(DataTable odaVerisi)
        {
            int toplamKapasite = 0;
            int toplamDolu = 0;

            foreach (DataRow satir in odaVerisi.Rows)
            {
                toplamKapasite += Convert.ToInt32(satir["Kapasite"]);
                toplamDolu += Convert.ToInt32(satir["DoluSayisi"]);
            }

            int oran = 0;
            if (toplamKapasite > 0)
            {
                oran = (int)Math.Round(toplamDolu * 100.0 / toplamKapasite);
            }

            dolulukDegeri.Text = "%" + oran;
            dolulukAltYazisi.Text = toplamDolu + " / " + toplamKapasite + " kişi";
        }

        private void OdemeDurumuKartiniDoldur(DataTable odemeVerisi)
        {
            int odendiAdet = 0;
            int odenmediAdet = 0;

            foreach (DataRow satir in odemeVerisi.Rows)
            {
                if (satir["Durum"].ToString() == "Odendi")
                {
                    odendiAdet++;
                }
                else
                {
                    odenmediAdet++;
                }
            }

            odemeDurumuDegeri.Text = odendiAdet + " ödendi";
            odemeDurumuAltYazisi.Text = odenmediAdet + " ödeme ödenmedi";
        }

        private void BorcluPaneliDoldur(DataTable borcluVerisi)
        {
            borcluListesi.DataSource = borcluVerisi;

            if (borcluListesi.Columns["OgrenciID"] != null)
            {
                borcluListesi.Columns["OgrenciID"].Visible = false;
            }

            if (borcluListesi.Columns["Ad"] != null)
            {
                borcluListesi.Columns["Ad"].HeaderText = "Ad";
                borcluListesi.Columns["Ad"].FillWeight = 33;
            }

            if (borcluListesi.Columns["Soyad"] != null)
            {
                borcluListesi.Columns["Soyad"].HeaderText = "Soyad";
                borcluListesi.Columns["Soyad"].FillWeight = 33;
            }

            if (borcluListesi.Columns["ToplamBorc"] != null)
            {
                DataGridViewColumn borcKolonu = borcluListesi.Columns["ToplamBorc"];
                borcKolonu.HeaderText = "Toplam Borç";
                borcKolonu.DefaultCellStyle.Format = "N2";
                borcKolonu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                borcKolonu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                borcKolonu.FillWeight = 34;
            }

            borcluSayisiEtiketi.Text = borcluVerisi.Rows.Count + " öğrenci";
            borcluListesi.ClearSelection();
        }

        private void BilgiKartlariniDoldur(DataTable enCokBorcluVerisi, DataTable bosOdaVerisi)
        {
            if (enCokBorcluVerisi.Rows.Count > 0)
            {
                DataRow satir = enCokBorcluVerisi.Rows[0];
                enCokBorcluAdi.Text = satir["Ad"].ToString() + " " + satir["Soyad"].ToString();
                enCokBorcluTutari.Text = Convert.ToDecimal(satir["ToplamBorc"]).ToString("N2") + " TL borç";
            }
            else
            {
                enCokBorcluAdi.Text = "Borçlu yok";
                enCokBorcluTutari.Text = "Borç bulunmuyor";
            }

            int bosOdaSayisi = bosOdaVerisi.Rows.Count;
            int bosYerSayisi = 0;

            foreach (DataRow satir in bosOdaVerisi.Rows)
            {
                bosYerSayisi += Convert.ToInt32(satir["BosYer"]);
            }

            bosOdaDegeri.Text = bosOdaSayisi + " oda";
            bosOdaAltYazisi.Text = bosYerSayisi + " boş yer";
        }

        private void panelMenusu_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void ogrencilerMenusu_Click(object sender, EventArgs e)
        {
            using (Form1 form = new Form1())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }

        private void odemelerMenusu_Click(object sender, EventArgs e)
        {
            using (FormOdeme form = new FormOdeme())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }
        private void girisCikisMenusu_Click(object sender, EventArgs e)
        {
            using (FormGirisCikis form = new FormGirisCikis())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }

        private void personelMenusu_Click(object sender, EventArgs e)
        {
            using (FormPersonel form = new FormPersonel())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }

        private void giderlerMenusu_Click(object sender, EventArgs e)
        {
            using (FormGider form = new FormGider())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }

        private void raporlarMenusu_Click(object sender, EventArgs e)
        {
            using (FormRaporlar form = new FormRaporlar())
            {
                form.ShowDialog();
            }
            VerileriYukle();
        }

        private void yenileButonu_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void cikisButonu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
