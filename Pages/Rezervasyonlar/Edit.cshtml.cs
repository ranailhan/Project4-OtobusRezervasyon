using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Rezervasyonlar
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Rezervasyon Rezervasyon { get; set; } = new Rezervasyon();

        public List<SelectListItem> YolcuListesi { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> OtobusListesi { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> SoforListesi { get; set; } = new List<SelectListItem>();
        public string? ErrorMessage { get; set; }

        public void OnGet(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = "SELECT ID, YolcuID, OtobusID, SoforID, KoltukNo, Fiyat, Tarih FROM Rezervasyonlar WHERE ID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Rezervasyon = new Rezervasyon
                                {
                                    ID = reader.GetInt32(0),
                                    YolcuID = reader.GetInt32(1),
                                    OtobusID = reader.GetInt32(2),
                                    SoforID = reader.GetInt32(3),
                                    KoltukNo = reader.GetInt32(4),
                                    Fiyat = reader.GetDecimal(5),
                                    Tarih = reader.GetDateTime(6)
                                };
                            }
                        }
                    }
                }
                LoadDropdownData();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Veri yüklenirken hata olustu: {ex.Message}";
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdownData();
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // Çakisan koltuk kontrolü (kendi ID'si haric)
                    string checkSql = @"
                        SELECT COUNT(1) FROM Rezervasyonlar 
                        WHERE OtobusID = @otobusId AND KoltukNo = @koltukNo AND CAST(Tarih AS DATE) = CAST(@tarih AS DATE) AND ID != @id";
                    using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@otobusId", Rezervasyon.OtobusID);
                        checkCommand.Parameters.AddWithValue("@koltukNo", Rezervasyon.KoltukNo);
                        checkCommand.Parameters.AddWithValue("@tarih", Rezervasyon.Tarih);
                        checkCommand.Parameters.AddWithValue("@id", Rezervasyon.ID);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                        if (count > 0)
                        {
                            ErrorMessage = "Secilen koltuk bu otobüs ve tarih için zaten rezerve edilmis.";
                            LoadDropdownData();
                            return Page();
                        }
                    }

                    // Güncelleme sorgusu
                    string sql = @"
                        UPDATE Rezervasyonlar 
                        SET YolcuID = @yolcuId, OtobusID = @otobusId, SoforID = @soforId, KoltukNo = @koltukNo, Fiyat = @fiyat, Tarih = @tarih 
                        WHERE ID = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@yolcuId", Rezervasyon.YolcuID);
                        command.Parameters.AddWithValue("@otobusId", Rezervasyon.OtobusID);
                        command.Parameters.AddWithValue("@soforId", Rezervasyon.SoforID);
                        command.Parameters.AddWithValue("@koltukNo", Rezervasyon.KoltukNo);
                        command.Parameters.AddWithValue("@fiyat", Rezervasyon.Fiyat);
                        command.Parameters.AddWithValue("@tarih", Rezervasyon.Tarih);
                        command.Parameters.AddWithValue("@id", Rezervasyon.ID);

                        command.ExecuteNonQuery();
                    }
                }
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Güncelleme sirasinda bir hata olustu: {ex.Message}";
                LoadDropdownData();
                return Page();
            }
        }

        private void LoadDropdownData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // Yolculari Cek
                    using (SqlCommand command = new SqlCommand("SELECT ID, Ad, Soyad, TC FROM Yolcular", connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            YolcuListesi.Add(new SelectListItem
                            {
                                Value = reader.GetInt32(0).ToString(),
                                Text = $"{reader.GetString(1)} {reader.GetString(2)} (TC: {reader.GetString(3)})",
                                Selected = (reader.GetInt32(0) == Rezervasyon.YolcuID)
                            });
                        }
                    }

                    // Otobüsleri Cek
                    using (SqlCommand command = new SqlCommand("SELECT ID, Plaka, Model FROM Otobusler", connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            OtobusListesi.Add(new SelectListItem
                            {
                                Value = reader.GetInt32(0).ToString(),
                                Text = $"{reader.GetString(1)} - {reader.GetString(2)}",
                                Selected = (reader.GetInt32(0) == Rezervasyon.OtobusID)
                            });
                        }
                    }

                    // Soförleri Cek
                    using (SqlCommand command = new SqlCommand("SELECT ID, Ad, Soyad FROM Soforler", connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SoforListesi.Add(new SelectListItem
                            {
                                Value = reader.GetInt32(0).ToString(),
                                Text = $"{reader.GetString(1)} {reader.GetString(2)}",
                                Selected = (reader.GetInt32(0) == Rezervasyon.SoforID)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading dropdown data: " + ex.Message);
            }
        }
    }
}
