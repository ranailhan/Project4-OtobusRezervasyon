using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OtobusRezervasyon.Pages
{
    public class BiletlerimModel : PageModel
    {
        public List<BiletDetailViewModel> Biletler { get; set; } = new List<BiletDetailViewModel>();
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            LoadMemberTickets();
        }

        public IActionResult OnGetDownloadTicketPdf(int rezId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToPage("/UyeGiris");
            }

            int yolcuId = Convert.ToInt32(userIdClaim.Value);
            var bilet = GetTicketDetails(rezId, yolcuId);

            if (bilet == null)
            {
                ErrorMessage = "Bilet bulunamadi veya bu bilete erisim yetkiniz yok.";
                LoadMemberTickets();
                return Page();
            }

            // QuestPDF ile Bilet PDF'i olusturma
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(200, 120, Unit.Millimetre); // Bilet boyutu
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    // Cerceve ve Tasarim
                    page.Content().Border(2).BorderColor(Colors.Grey.Lighten1).Padding(10).Column(col =>
                    {
                        // Header
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("BiletYolu Seyahat Bileti").SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);
                            row.RelativeItem().AlignRight().Text($"Bilet No: #{bilet.ID}").Bold().FontSize(12);
                        });

                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Yolcu Bilgileri
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Yolcu Adi:").FontSize(9).FontColor(Colors.Grey.Medium);
                                c.Item().Text(bilet.YolcuAdSoyad).Bold().FontSize(11);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("T.C. Kimlik:").FontSize(9).FontColor(Colors.Grey.Medium);
                                c.Item().Text(bilet.YolcuTC).Bold().FontSize(11);
                            });
                        });

                        col.Item().PaddingVertical(5);

                        // Seyahat Bilgileri
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Otobüs Plaka:").FontSize(9).FontColor(Colors.Grey.Medium);
                                c.Item().Text(bilet.OtobusPlaka).Bold();
                                c.Item().Text(bilet.OtobusModel).FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Koltuk No:").FontSize(9).FontColor(Colors.Grey.Medium);
                                c.Item().Text(bilet.KoltukNo.ToString()).Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Tarih / Saat:").FontSize(9).FontColor(Colors.Grey.Medium);
                                c.Item().Text(bilet.Tarih.ToString("dd.MM.yyyy HH:mm")).Bold();
                            });
                        });

                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Fiyat ve Kaptan
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"Kaptan: {bilet.SoforAdSoyad}").FontSize(9).Italic();
                            row.RelativeItem().AlignRight().Text($"Bilet Ücreti: {bilet.Fiyat:C2}").Bold().FontSize(12).FontColor(Colors.Green.Medium);
                        });
                    });
                });
            });

            var pdfBytes = doc.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Bilet_{bilet.ID}.pdf");
        }

        private void LoadMemberTickets()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return;

            int yolcuId = Convert.ToInt32(userIdClaim.Value);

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
                        WHERE r.YolcuID = @yolcuId
                        ORDER BY r.Tarih DESC";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@yolcuId", yolcuId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Biletler.Add(new BiletDetailViewModel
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
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Biletler yüklenirken hata olustu: {ex.Message}";
            }
        }

        private BiletDetailViewModel? GetTicketDetails(int rezId, int yolcuId)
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
                        WHERE r.ID = @rezId AND r.YolcuID = @yolcuId";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@rezId", rezId);
                        command.Parameters.AddWithValue("@yolcuId", yolcuId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new BiletDetailViewModel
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting single ticket: " + ex.Message);
            }
            return null;
        }
    }
}
