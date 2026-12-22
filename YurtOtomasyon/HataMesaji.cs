using System;
using System.Data.SqlClient;

namespace YurtOtomasyon
{
    public static class HataMesaji
    {
        public static string Cevir(Exception hata)
        {
            SqlException sqlHatasi = hata as SqlException;

            if (sqlHatasi == null)
            {
                return "Beklenmeyen bir hata oluştu.";
            }

            if (sqlHatasi.Number == 2601 || sqlHatasi.Number == 2627)
            {
                return "Bu TC ile kayıtlı bir öğrenci zaten var.";
            }

            if (sqlHatasi.Number == 547)
            {
                if (sqlHatasi.Message.Contains("CHECK"))
                {
                    return "Girilen değer izin verilen aralıkta değil.";
                }

                if (sqlHatasi.Message.Contains("DELETE"))
                {
                    return "Bu kayıt başka bir tabloda kullanıldığı için silinemez.";
                }

                return "Girilen ID değeriyle eşleşen kayıt bulunamadı.";
            }

            if (sqlHatasi.Number == 2628 || sqlHatasi.Number == 8152)
            {
                return "Girilen bilgilerden biri izin verilen uzunluğu aşıyor.";
            }

            if (sqlHatasi.Number == 8114)
            {
                return "Girilen değerlerden biri sayı biçiminde değil.";
            }

            if (sqlHatasi.Number == 8115)
            {
                return "Girilen sayı izin verilen sınırın dışında.";
            }

            if (sqlHatasi.Number == 515)
            {
                return "Zorunlu alanlardan biri boş bırakılmış.";
            }

            if (sqlHatasi.Number >= 50000)
            {
                return sqlHatasi.Message;
            }

            return "Veritabanına bağlanılamadı veya işlem sırasında bir hata oluştu.";
        }
    }
}
