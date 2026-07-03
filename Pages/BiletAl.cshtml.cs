using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages
{
    public class BiletAlModel : PageModel
    {
        public List<SeferViewModel> Seferler { get; set; } = new List<SeferViewModel>();
        public List<int> DoluKoltuklar { get; set; } = new List<int>();

        [BindProperty(SupportsGet = true)]
        public string Nereden { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Nereye { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Tarih { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        [BindProperty(SupportsGet = true)]
        public int Step { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int SelectedOtobusId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int SelectedSoforId { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal SelectedFiyat { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedSaat { get; set; } = string.Empty;

        [BindProperty]
        public int ChosenKoltukNo { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Eger üye giris yapip geri yönlendirildiyse ve secili bilet varsa dogrudan satin almayi gerceklestirelim!
            if (User.Identity?.IsAuthenticated == true && TempData.ContainsKey("TempKoltukNo"))
            {
                ProcessAutoBooking();
                return;
            }

            if (Step == 1)
            {
                if (!string.IsNullOrEmpty(Nereden) && !string.IsNullOrEmpty(Nereye))
                {
                    LoadSimulatedVoyages();
                }
            }
            else if (Step == 2)
            {
                LoadBusySeats();
            }
        }

        public IActionResult OnPost()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                // Giris yapilmamissa secilen bilgileri saklayip giris ekranina yönlendir
                TempData["TempOtobusId"] = SelectedOtobusId;
                TempData["TempSoforId"] = SelectedSoforId;
                TempData["TempKoltukNo"] = ChosenKoltukNo;
                TempData["TempFiyat"] = SelectedFiyat;
                TempData["TempTarih"] = Tarih;
                TempData["TempSaat"] = SelectedSaat;
                TempData["TempNereden"] = Nereden;
                TempData["TempNereye"] = Nereye;

                return RedirectToPage("/UyeGiris", new { returnUrl = "/BiletAl" });
            }

            return MakeReservation(SelectedOtobusId, SelectedSoforId, ChosenKoltukNo, SelectedFiyat, Tarih, SelectedSaat);
        }

        private void ProcessAutoBooking()
        {
            try
            {
                int otobusId = Convert.ToInt32(TempData["TempOtobusId"]);
                int soforId = Convert.ToInt32(TempData["TempSoforId"]);
                int koltukNo = Convert.ToInt32(TempData["TempKoltukNo"]);
                decimal fiyat = Convert.ToDecimal(TempData["TempFiyat"]);
                string tarihStr = TempData["TempTarih"]?.ToString() ?? DateTime.Now.ToString("yyyy-MM-dd");
                string saat = TempData["TempSaat"]?.ToString() ?? "10:00";

                var result = MakeReservation(otobusId, soforId, koltukNo, fiyat, tarihStr, saat);
                if (result is RedirectToPageResult redirectResult)
                {
                    Response.Redirect(Url.Page(redirectResult.PageName, redirectResult.RouteValues) ?? "/BiletAl");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Otomatik rezervasyon sirasinda hata olustu: {ex.Message}";
                Step = 1;
            }
        }

        private IActionResult MakeReservation(int otobusId, int soforId, int koltukNo, decimal fiyat, string tarihStr, string saat)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                ErrorMessage = "Yolcu kimligi bulunamadi.";
                return Page();
            }

            int yolcuId = Convert.ToInt32(userIdClaim.Value);
            DateTime seyahatTarihi = DateTime.Parse($"{tarihStr} {saat}");

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // Koltuk doluluk kontrolü
                    string checkSql = "SELECT COUNT(1) FROM Rezervasyonlar WHERE OtobusID = @otobusId AND KoltukNo = @koltukNo AND CAST(Tarih AS DATE) = CAST(@tarih AS DATE)";
                    using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@otobusId", otobusId);
                        checkCommand.Parameters.AddWithValue("@koltukNo", koltukNo);
                        checkCommand.Parameters.AddWithValue("@tarih", seyahatTarihi);

                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                        if (count > 0)
                        {
                            ErrorMessage = "Sectiginiz koltuk son anda baska bir yolcu tarafından rezerve edildi. Lütfen baska bir koltuk secin.";
                            Step = 2;
                            SelectedOtobusId = otobusId;
                            SelectedSoforId = soforId;
                            SelectedFiyat = fiyat;
                            SelectedSaat = saat;
                            LoadBusySeats();
                            return Page();
                        }
                    }

                    // Rezervasyonu Ekle
                    string sql = @"
                        INSERT INTO Rezervasyonlar (YolcuID, OtobusID, SoforID, KoltukNo, Fiyat, Tarih) 
                        OUTPUT INSERTED.ID
                        VALUES (@yolcuId, @otobusId, @soforId, @koltukNo, @fiyat, @tarih)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@yolcuId", yolcuId);
                        command.Parameters.AddWithValue("@otobusId", otobusId);
                        command.Parameters.AddWithValue("@soforId", soforId);
                        command.Parameters.AddWithValue("@koltukNo", koltukNo);
                        command.Parameters.AddWithValue("@fiyat", fiyat);
                        command.Parameters.AddWithValue("@tarih", seyahatTarihi);

                        int newRezId = (int)command.ExecuteScalar();
                        return RedirectToPage("/BiletSonuc", new { id = newRezId });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Bilet satin alinirken veritabanı hatasi olustu: {ex.Message}";
                return Page();
            }
        }

        private void LoadBusySeats()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    string sql = "SELECT KoltukNo FROM Rezervasyonlar WHERE OtobusID = @otobusId AND CAST(Tarih AS DATE) = CAST(@tarih AS DATE)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@otobusId", SelectedOtobusId);
                        command.Parameters.AddWithValue("@tarih", DateTime.Parse(Tarih));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DoluKoltuklar.Add(reader.GetInt32(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading busy seats: " + ex.Message);
            }
        }

        private void LoadSimulatedVoyages()
        {
            var buses = new List<Otobus>();
            var drivers = new List<Sofor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Plaka, Kapasite, Model FROM Otobusler", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            buses.Add(new Otobus
                            {
                                ID = r.GetInt32(0),
                                Plaka = r.GetString(1),
                                Kapasite = r.GetInt32(2),
                                Model = r.GetString(3)
                            });
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Ad, Soyad FROM Soforler", connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            drivers.Add(new Sofor
                            {
                                ID = r.GetInt32(0),
                                Ad = r.GetString(1),
                                Soyad = r.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading data: " + ex.Message);
            }

            if (buses.Count == 0 || drivers.Count == 0)
                return;

            // Otobüs ve Soförleri eslestirerek 3 farkli sefer saati simüle edelim
            string[] times = { "09:00", "13:30", "21:00" };
            decimal[] basePrices = { 500, 600, 750 };

            for (int i = 0; i < buses.Count; i++)
            {
                var bus = buses[i];
                var driver = drivers[i % drivers.Count];
                var time = times[i % times.Length];
                var price = basePrices[i % basePrices.Length];

                Seferler.Add(new SeferViewModel
                {
                    OtobusID = bus.ID,
                    Plaka = bus.Plaka,
                    Model = bus.Model,
                    SoforID = driver.ID,
                    SoforAdSoyad = $"{driver.Ad} {driver.Soyad}",
                    Nereden = Nereden,
                    Nereye = Nereye,
                    Saat = time,
                    Fiyat = price
                });
            }
        }
    }

    public class SeferViewModel
    {
        public int OtobusID { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int SoforID { get; set; }
        public string SoforAdSoyad { get; set; } = string.Empty;
        public string Nereden { get; set; } = string.Empty;
        public string Nereye { get; set; } = string.Empty;
        public string Saat { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
    }
}
