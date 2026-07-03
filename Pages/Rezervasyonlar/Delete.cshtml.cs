using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Rezervasyonlar
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public RezervasyonViewModel Rezervasyon { get; set; } = new RezervasyonViewModel();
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
                               y.Ad AS YolcuAd, y.Soyad AS YolcuSoyad,
                               o.Plaka AS OtobusPlaka,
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
                                Rezervasyon = new RezervasyonViewModel
                                {
                                    ID = reader.GetInt32(0),
                                    KoltukNo = reader.GetInt32(1),
                                    Fiyat = reader.GetDecimal(2),
                                    Tarih = reader.GetDateTime(3),
                                    YolcuAdSoyad = $"{reader.GetString(4)} {reader.GetString(5)}",
                                    OtobusPlaka = reader.GetString(6),
                                    SoforAdSoyad = $"{reader.GetString(7)} {reader.GetString(8)}"
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Veri yüklenirken hata olustu: {ex.Message}";
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Rezervasyonlar WHERE ID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", Rezervasyon.ID);
                        command.ExecuteNonQuery();
                    }
                }
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Silme sirasinda bir hata olustu: {ex.Message}";
                return Page();
            }
        }
    }
}
