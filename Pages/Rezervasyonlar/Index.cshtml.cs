using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Rezervasyonlar
{
    public class IndexModel : PageModel
    {
        public List<RezervasyonViewModel> Rezervasyonlar { get; set; } = new List<RezervasyonViewModel>();
        public string AraMetni { get; set; } = string.Empty;

        public void OnGet(string araMetni = "")
        {
            AraMetni = araMetni;

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = @"
                        SELECT r.ID, r.KoltukNo, r.Fiyat, r.Tarih, 
                               y.Ad AS YolcuAd, y.Soyad AS YolcuSoyad,
                               o.Plaka AS OtobusPlaka,
                               s.Ad AS SoforAd, s.Soyad AS SoforSoyad
                        FROM Rezervasyonlar r
                        INNER JOIN Yolcular y ON r.YolcuID = y.ID
                        INNER JOIN Otobusler o ON r.OtobusID = o.ID
                        INNER JOIN Soforler s ON r.SoforID = s.ID";

                    if (!string.IsNullOrEmpty(araMetni))
                    {
                        sql += " WHERE y.Ad LIKE @ara OR y.Soyad LIKE @ara OR o.Plaka LIKE @ara";
                    }

                    sql += " ORDER BY r.Tarih DESC";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrEmpty(araMetni))
                        {
                            command.Parameters.AddWithValue("@ara", "%" + araMetni + "%");
                        }

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new RezervasyonViewModel
                                {
                                    ID = reader.GetInt32(0),
                                    KoltukNo = reader.GetInt32(1),
                                    Fiyat = reader.GetDecimal(2),
                                    Tarih = reader.GetDateTime(3),
                                    YolcuAdSoyad = $"{reader.GetString(4)} {reader.GetString(5)}",
                                    OtobusPlaka = reader.GetString(6),
                                    SoforAdSoyad = $"{reader.GetString(7)} {reader.GetString(8)}"
                                };
                                Rezervasyonlar.Add(model);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading reservations: " + ex.Message);
            }
        }
    }

    public class RezervasyonViewModel
    {
        public int ID { get; set; }
        public string YolcuAdSoyad { get; set; } = string.Empty;
        public string OtobusPlaka { get; set; } = string.Empty;
        public string SoforAdSoyad { get; set; } = string.Empty;
        public int KoltukNo { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
    }
}
