using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages
{
    public class BiletSonucModel : PageModel
    {
        public BiletDetailViewModel Bilet { get; set; } = new BiletDetailViewModel();
        public string? ErrorMessage { get; set; }

        public void OnGet(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = @"
                        SELECT r.ID, r.KoltukNo, r.Fiyat, r.Tarih, 
                               y.Ad AS YolcuAd, y.Soyad AS YolcuSoyad, y.TC AS YolcuTC, y.Telefon AS YolcuTel,
                               o.Plaka AS OtobusPlaka, o.Model AS OtobusModel,
                               s.Ad AS SoforAd, s.Soyad AS SoforSoyad
                        FROM Rezervasyonlar r
                        INNER JOIN Yolcular y ON r.YolcuID = y.ID
                        INNER JOIN Otobusler o ON r.OtobusID = o.ID
                        INNER JOIN Soforler s ON r.SoforID = s.ID
                        WHERE r.ID = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Bilet = new BiletDetailViewModel
                                {
                                    ID = reader.GetInt32(0),
                                    KoltukNo = reader.GetInt32(1),
                                    Fiyat = reader.GetDecimal(2),
                                    Tarih = reader.GetDateTime(3),
                                    YolcuAdSoyad = $"{reader.GetString(4)} {reader.GetString(5)}",
                                    YolcuTC = reader.GetString(6),
                                    YolcuTelefon = reader.GetString(7),
                                    OtobusPlaka = reader.GetString(8),
                                    OtobusModel = reader.GetString(9),
                                    SoforAdSoyad = $"{reader.GetString(10)} {reader.GetString(11)}"
                                };
                            }
                            else
                            {
                                ErrorMessage = "Bilet bulunamadi.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Bilet bilgileri yüklenirken hata olustu: {ex.Message}";
            }
        }
    }

    public class BiletDetailViewModel
    {
        public int ID { get; set; }
        public string YolcuAdSoyad { get; set; } = string.Empty;
        public string YolcuTC { get; set; } = string.Empty;
        public string YolcuTelefon { get; set; } = string.Empty;
        public string OtobusPlaka { get; set; } = string.Empty;
        public string OtobusModel { get; set; } = string.Empty;
        public string SoforAdSoyad { get; set; } = string.Empty;
        public int KoltukNo { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
    }
}
