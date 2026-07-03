using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OtobusRezervasyon.Pages.Raporlar
{
    public class IndexModel : PageModel
    {
        public List<RaporViewModel> Raporlar { get; set; } = new List<RaporViewModel>();
        
        [BindProperty(SupportsGet = true)]
        public string AraMetni { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string BaslangicTarihi { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string BitisTarihi { get; set; } = string.Empty;

        public void OnGet(string araMetni = "", string baslangic = "", string bitis = "")
        {
            AraMetni = araMetni;
            BaslangicTarihi = baslangic;
            BitisTarihi = bitis;

            var list = GetReportData();

            // Filtreleme (LINQ ile)
            if (!string.IsNullOrEmpty(araMetni))
            {
                list = list.Where(r => r.YolcuAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase) || 
                                      r.OtobusPlaka.Contains(araMetni, StringComparison.OrdinalIgnoreCase) ||
                                      r.SoforAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(baslangic) && DateTime.TryParse(baslangic, out DateTime dtBaslangic))
            {
                list = list.Where(r => r.Tarih >= dtBaslangic).ToList();
            }

            if (!string.IsNullOrEmpty(bitis) && DateTime.TryParse(bitis, out DateTime dtBitis))
            {
                list = list.Where(r => r.Tarih <= dtBitis.AddDays(1)).ToList();
            }

            Raporlar = list;
        }

        public IActionResult OnGetExportExcel(string araMetni = "", string baslangic = "", string bitis = "")
        {
            ExcelPackage.License.SetNonCommercialPersonal("Backend softito");

            var list = GetReportData();

            // Filtreleme (LINQ ile)
            if (!string.IsNullOrEmpty(araMetni))
            {
                list = list.Where(r => r.YolcuAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase) || 
                                      r.OtobusPlaka.Contains(araMetni, StringComparison.OrdinalIgnoreCase) ||
                                      r.SoforAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(baslangic) && DateTime.TryParse(baslangic, out DateTime dtBaslangic))
            {
                list = list.Where(r => r.Tarih >= dtBaslangic).ToList();
            }

            if (!string.IsNullOrEmpty(bitis) && DateTime.TryParse(bitis, out DateTime dtBitis))
            {
                list = list.Where(r => r.Tarih <= dtBitis.AddDays(1)).ToList();
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Rezervasyon Raporu");

                // Basliklar
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Yolcu Adi Soyadi";
                worksheet.Cells[1, 3].Value = "Yolcu TC";
                worksheet.Cells[1, 4].Value = "Yolcu Telefon";
                worksheet.Cells[1, 5].Value = "Otobüs Plakasi";
                worksheet.Cells[1, 6].Value = "Otobüs Modeli";
                worksheet.Cells[1, 7].Value = "Soför Adi Soyadi";
                worksheet.Cells[1, 8].Value = "Koltuk No";
                worksheet.Cells[1, 9].Value = "Bilet Fiyati";
                worksheet.Cells[1, 10].Value = "Seyahat Tarihi";

                // Stil ayarla
                using (var range = worksheet.Cells[1, 1, 1, 10])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185)); // Mavi
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Verileri bas
                int rowNumber = 2;
                foreach (var item in list)
                {
                    worksheet.Cells[rowNumber, 1].Value = item.ID;
                    worksheet.Cells[rowNumber, 2].Value = item.YolcuAdSoyad;
                    worksheet.Cells[rowNumber, 3].Value = item.YolcuTC;
                    worksheet.Cells[rowNumber, 4].Value = item.YolcuTelefon;
                    worksheet.Cells[rowNumber, 5].Value = item.OtobusPlaka;
                    worksheet.Cells[rowNumber, 6].Value = item.OtobusModel;
                    worksheet.Cells[rowNumber, 7].Value = item.SoforAdSoyad;
                    worksheet.Cells[rowNumber, 8].Value = item.KoltukNo;
                    worksheet.Cells[rowNumber, 9].Value = item.Fiyat;
                    worksheet.Cells[rowNumber, 9].Style.Numberformat.Format = "₺#,##0.00";
                    worksheet.Cells[rowNumber, 10].Value = item.Tarih.ToString("dd.MM.yyyy HH:mm");

                    rowNumber++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                var fileBytes = package.GetAsByteArray();
                string fileName = $"RezervasyonRaporu_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        public IActionResult OnGetExportPdf(string araMetni = "", string baslangic = "", string bitis = "")
        {
            var list = GetReportData();

            // Filtreleme (LINQ ile)
            if (!string.IsNullOrEmpty(araMetni))
            {
                list = list.Where(r => r.YolcuAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase) || 
                                      r.OtobusPlaka.Contains(araMetni, StringComparison.OrdinalIgnoreCase) ||
                                      r.SoforAdSoyad.Contains(araMetni, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(baslangic) && DateTime.TryParse(baslangic, out DateTime dtBaslangic))
            {
                list = list.Where(r => r.Tarih >= dtBaslangic).ToList();
            }

            if (!string.IsNullOrEmpty(bitis) && DateTime.TryParse(bitis, out DateTime dtBitis))
            {
                list = list.Where(r => r.Tarih <= dtBitis.AddDays(1)).ToList();
            }

            var pdfDocument = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    // Üst Bilgi (Header)
                    page.Header()
                        .Column(column =>
                        {
                            column.Item().Text("Otobus Rezervasyon Raporu").SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);
                            column.Item().Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
                            column.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });

                    // Icerik (Content)
                    page.Content()
                        .PaddingTop(10)
                        .Table(table =>
                        {
                            // Sütun genislikleri
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30);   // ID
                                columns.RelativeColumn(2);    // Yolcu Ad Soyad
                                columns.RelativeColumn(1.2f); // TC
                                columns.RelativeColumn(1.2f); // Otobüs Plaka
                                columns.RelativeColumn(1.8f); // Soför Ad Soyad
                                columns.ConstantColumn(40);   // Koltuk
                                columns.ConstantColumn(60);   // Fiyat
                                columns.RelativeColumn(1.5f); // Tarih
                            });

                            // Tablo Basliklari (Header Row)
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("ID").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Yolcu").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("TC").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Otobus").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Sofor").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Koltuk").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Fiyat").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Tarih").Bold();
                            });

                            // Veriler
                            foreach (var item in list)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.ID.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.YolcuAdSoyad);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.YolcuTC);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.OtobusPlaka);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.SoforAdSoyad);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.KoltukNo.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Fiyat.ToString("C2"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item.Tarih.ToString("dd.MM.yyyy HH:mm"));
                            }
                        });

                    // Alt Bilgi (Footer)
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            });

            var pdfBytes = pdfDocument.GeneratePdf();
            string fileName = $"RezervasyonRaporu_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        private List<RaporViewModel> GetReportData()
        {
            List<Rezervasyon> rezervasyonlar = new List<Rezervasyon>();
            List<Yolcu> yolcular = new List<Yolcu>();
            List<Otobus> otobusler = new List<Otobus>();
            List<Sofor> soforler = new List<Sofor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // 1. Rezervasyonlari Cek
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, YolcuID, OtobusID, SoforID, KoltukNo, Fiyat, Tarih FROM Rezervasyonlar", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            rezervasyonlar.Add(new Rezervasyon
                            {
                                ID = r.GetInt32(0),
                                YolcuID = r.GetInt32(1),
                                OtobusID = r.GetInt32(2),
                                SoforID = r.GetInt32(3),
                                KoltukNo = r.GetInt32(4),
                                Fiyat = r.GetDecimal(5),
                                Tarih = r.GetDateTime(6)
                            });
                        }
                    }

                    // 2. Yolculari Cek
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Ad, Soyad, TC, Telefon FROM Yolcular", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            yolcular.Add(new Yolcu
                            {
                                ID = r.GetInt32(0),
                                Ad = r.IsDBNull(1) ? "" : r.GetString(1),
                                Soyad = r.IsDBNull(2) ? "" : r.GetString(2),
                                TC = r.IsDBNull(3) ? "" : r.GetString(3),
                                Telefon = r.IsDBNull(4) ? "" : r.GetString(4)
                            });
                        }
                    }

                    // 3. Otobüsleri Cek
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Plaka, Kapasite, Model FROM Otobusler", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            otobusler.Add(new Otobus
                            {
                                ID = r.GetInt32(0),
                                Plaka = r.IsDBNull(1) ? "" : r.GetString(1),
                                Kapasite = r.GetInt32(2),
                                Model = r.IsDBNull(3) ? "" : r.GetString(3)
                            });
                        }
                    }

                    // 4. Soförleri Cek
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Ad, Soyad, Telefon, Email FROM Soforler", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            soforler.Add(new Sofor
                            {
                                ID = r.GetInt32(0),
                                Ad = r.IsDBNull(1) ? "" : r.GetString(1),
                                Soyad = r.IsDBNull(2) ? "" : r.GetString(2),
                                Telefon = r.IsDBNull(3) ? "" : r.GetString(3),
                                Email = r.IsDBNull(4) ? "" : r.GetString(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching data for report: " + ex.Message);
            }

            // LINQ Join ile Tablolari Birlestirme
            var query = from rez in rezervasyonlar
                        join yolcu in yolcular on rez.YolcuID equals yolcu.ID
                        join otobus in otobusler on rez.OtobusID equals otobus.ID
                        join sofor in soforler on rez.SoforID equals sofor.ID
                        select new RaporViewModel
                        {
                            ID = rez.ID,
                            YolcuAdSoyad = $"{yolcu.Ad} {yolcu.Soyad}",
                            YolcuTC = yolcu.TC,
                            YolcuTelefon = yolcu.Telefon,
                            OtobusPlaka = otobus.Plaka,
                            OtobusModel = otobus.Model,
                            SoforAdSoyad = $"{sofor.Ad} {sofor.Soyad}",
                            KoltukNo = rez.KoltukNo,
                            Fiyat = rez.Fiyat,
                            Tarih = rez.Tarih
                        };

            return query.ToList();
        }
    }

    public class RaporViewModel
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
