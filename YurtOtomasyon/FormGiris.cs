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
using System.Drawing.Drawing2D;

namespace YurtOtomasyon
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();

            KoseYuvarlat(girisKarti, 14);
            KoseYuvarlat(girisButonu, 10);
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

        private void girisButonu_Click(object sender, EventArgs e)
        {



            string kullaniciAdi = kullaniciAdiKutusu.Text.Trim();
            string sifre = sifreKutusu.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            string baglantiCumlesi = "Data Source=.;Initial Catalog=YurtOtomasyon;Integrated Security=True";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand("sp_YoneticiGiris", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@Sifre", sifre);

                    SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);

                    if (tablo.Rows.Count > 0)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                        sifreKutusu.Clear();
                        sifreKutusu.Focus();
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Giriş yapılamadı: " + HataMesaji.Cevir(hata));
            }
        }
    }
}
