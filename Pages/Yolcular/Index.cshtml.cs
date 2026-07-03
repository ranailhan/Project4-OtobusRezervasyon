using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Yolcular
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public List<Yolcu> Yolcular { get; set; } = new List<Yolcu>();

        public string AraAlani { get; set; }
        public string AraMetni { get; set; }

        public void OnGet(string araAlani = "Ad", string araMetni = "")
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            AraAlani = araAlani;
            AraMetni = araMetni;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Yolcular";

                    if (!string.IsNullOrEmpty(araMetni))
                    {
                        if (araAlani == "Ad")
                            sql += " WHERE Ad LIKE @ara";
                        else if (araAlani == "Soyad")
                            sql += " WHERE Soyad LIKE @ara";
                        else if (araAlani == "TC")
                            sql += " WHERE TC LIKE @ara";
                    }

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrEmpty(araMetni))
                            command.Parameters.AddWithValue("@ara", "%" + araMetni + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Yolcu yolcu = new Yolcu()
                                {
                                    ID = reader.GetInt32(0),
                                    Ad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                    Soyad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    TC = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    Telefon = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                                Yolcular.Add(yolcu);
                            }
                        }
                    }
                }
            }
            catch { }
        }
    }
}
