using System;
using Microsoft.Data.SqlClient;

namespace OtobusRezervasyon.Models
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; set; } = "Server=.;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;";

        public static void InitializeDatabase()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // 1. Kullanicilar Tablosu
                    string createKullanicilarTableSql = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Kullanicilar]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Kullanicilar] (
                                [ID] INT IDENTITY(1,1) PRIMARY KEY,
                                [KullaniciAdi] NVARCHAR(50) NOT NULL UNIQUE,
                                [Sifre] NVARCHAR(100) NOT NULL
                            );
                            
                            -- Varsayilan admin hesabi ekle
                            INSERT INTO [dbo].[Kullanicilar] (KullaniciAdi, Sifre) VALUES ('admin', 'admin123');
                        END";

                    using (SqlCommand command = new SqlCommand(createKullanicilarTableSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // 2. Rezervasyonlar Tablosu
                    string createRezervasyonlarTableSql = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Rezervasyonlar]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Rezervasyonlar] (
                                [ID] INT IDENTITY(1,1) PRIMARY KEY,
                                [YolcuID] INT NOT NULL,
                                [OtobusID] INT NOT NULL,
                                [SoforID] INT NOT NULL,
                                [KoltukNo] INT NOT NULL,
                                [Fiyat] DECIMAL(18,2) NOT NULL,
                                [Tarih] DATETIME NOT NULL,
                                CONSTRAINT FK_Rezervasyon_Yolcu FOREIGN KEY (YolcuID) REFERENCES Yolcular(ID) ON DELETE CASCADE,
                                CONSTRAINT FK_Rezervasyon_Otobus FOREIGN KEY (OtobusID) REFERENCES Otobusler(ID) ON DELETE CASCADE,
                                CONSTRAINT FK_Rezervasyon_Sofor FOREIGN KEY (SoforID) REFERENCES Soforler(ID) ON DELETE CASCADE
                            );
                        END";

                    using (SqlCommand command = new SqlCommand(createRezervasyonlarTableSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // 3. Yolcular Tablosuna Email ve Sifre Kolonlarini Ekleme (INFORMATION_SCHEMA ile daha saglam kontrol)
                    string alterYolcularSql = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Yolcular' AND COLUMN_NAME = 'Email')
                        BEGIN
                            ALTER TABLE Yolcular ADD [Email] NVARCHAR(100) NULL;
                        END
                        
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Yolcular' AND COLUMN_NAME = 'Sifre')
                        BEGIN
                            ALTER TABLE Yolcular ADD [Sifre] NVARCHAR(100) NULL;
                        END";

                    using (SqlCommand command = new SqlCommand(alterYolcularSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // 4. Kullanicilar Tablosuna Rol ve YolcuID Kolonlarini Ekleme
                    string alterKullanicilarSql = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Kullanicilar' AND COLUMN_NAME = 'Rol')
                        BEGIN
                            ALTER TABLE Kullanicilar ADD [Rol] NVARCHAR(20) NOT NULL DEFAULT 'Admin';
                        END
                        
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Kullanicilar' AND COLUMN_NAME = 'YolcuID')
                        BEGIN
                            ALTER TABLE Kullanicilar ADD [YolcuID] INT NULL;
                            ALTER TABLE Kullanicilar ADD CONSTRAINT FK_Kullanici_Yolcu FOREIGN KEY (YolcuID) REFERENCES Yolcular(ID) ON DELETE CASCADE;
                        END";

                    using (SqlCommand command = new SqlCommand(alterKullanicilarSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database initialization failed: " + ex.Message);
            }
        }
    }
}
