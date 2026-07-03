using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Soforler
{
    public class EditModel : PageModel
    {

        public Sofor sofor = new Sofor();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
            string ID = Request.Query["ID"];
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "select * from Soforler where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            sofor.ID = reader.GetInt32(0);
                            sofor.Ad = reader.GetString(1);
                            sofor.Soyad = reader.GetString(2);
                            sofor.Telefon = reader.GetString(3);
                            sofor.Email = reader.GetString(4);
                        }
                    }
                }
            }
            catch { }
        }

        public void OnPost()
        {
            sofor.ID = int.Parse(Request.Form["ID"]);
            sofor.Ad = Request.Form["Ad"];
            sofor.Soyad = Request.Form["Soyad"];
            sofor.Telefon = Request.Form["Telefon"];
            sofor.Email = Request.Form["Email"];

            if (sofor.Ad.Length == 0 || sofor.Soyad.Length == 0 ||
                sofor.Telefon.Length == 0)
            {
                errorMessage = "Tüm alanlar zorunludur";
                return;
            }

            try
            {
                string connectionString = "Server=DESKTOP-UV22MJT;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "update Soforler set Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon, Email=@Email where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Ad", sofor.Ad);
                        command.Parameters.AddWithValue("@Soyad", sofor.Soyad);
                        command.Parameters.AddWithValue("@Telefon", sofor.Telefon);
                        command.Parameters.AddWithValue("@Email", sofor.Email ?? "");
                        command.Parameters.AddWithValue("@ID", sofor.ID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Kayýt baþarýlý";
            Response.Redirect("/Soforler/Index");
        }
    }
}

