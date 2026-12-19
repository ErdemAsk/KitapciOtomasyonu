using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KitapciOtomasyon
{
    public static class DbHelper
    {
        public static string BaglantiCumlesi
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["KitapciBaglanti"].ConnectionString;
            }
        }

        public static DataTable Listele(string procedureAdi, params SqlParameter[] parametreler)
        {
            DataTable tablo = new DataTable();

            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(procedureAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;

                if (parametreler != null)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                adaptor.Fill(tablo);
            }

            return tablo;
        }

        public static int Calistir(string procedureAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(procedureAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;

                if (parametreler != null)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }
    }
}
