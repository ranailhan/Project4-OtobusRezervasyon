using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using OtobusRezervasyon.Models;

namespace OtobusRezervasyon.Pages.Yolcular
{
    public class EditModel : PageModel
    {
        public Yolcu yolcuBilgi = new Yolcu();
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
                    string sql = "select * from Yolcular where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            yolcuBilgi.ID = reader.GetInt32(0);
                            yolcuBilgi.Ad = reader.GetString(1);
                            yolcuBilgi.Soyad = reader.GetString(2);
                            yolcuBilgi.TC = reader.GetString(3);
                            yolcuBilgi.Telefon = reader.GetString(4);
                        }
                    }
                }
            }
            catch { }
        }

        public void OnPost()
        {
            yolcuBilgi.ID = int.Parse(Request.Form["ID"]);
            yolcuBilgi.Ad = Request.Form["Ad"];
            yolcuBilgi.Soyad = Request.Form["Soyad"];
            yolcuBilgi.TC = Request.Form["TC"];
            yolcuBilgi.Telefon = Request.Form["Telefon"];

            if (yolcuBilgi.Ad.Length == 0 || yolcuBilgi.Soyad.Length == 0 ||
                yolcuBilgi.TC.Length == 0 || yolcuBilgi.Telefon.Length == 0)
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
                    string sql = "update Yolcular set Ad=@Ad, Soyad=@Soyad, TC=@TC, Telefon=@Telefon where ID=@ID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Ad", yolcuBilgi.Ad);
                        command.Parameters.AddWithValue("@Soyad", yolcuBilgi.Soyad);
                        command.Parameters.AddWithValue("@TC", yolcuBilgi.TC);
                        command.Parameters.AddWithValue("@Telefon", yolcuBilgi.Telefon);
                        command.Parameters.AddWithValue("@ID", yolcuBilgi.ID);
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
            Response.Redirect("/Yolcular/Index");
        }
    }
}

