using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ZstdSharp.Unsafe;

namespace SinavSistem
{
    public partial class Form2 : Form
    {
        private string _bolum;
        private List<Ders> dersler = new List<Ders>();
        private List<Ogrenci> ogrenciler = new List<Ogrenci>();
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";

        public Form2(string bolum)
        {
            InitializeComponent();
            ExcelPackage.License.SetNonCommercialOrganization("KOU");
            _bolum = bolum;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DerslikEkle derslikEkleForm = new DerslikEkle(_bolum);
            derslikEkleForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Dosyaları|*.xlsx;*.xls";
            ofd.Title = "Excel Dosyası Seçin";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                dersler.Clear(); // Eski listeyi temizle
                dersler = ExceldenDersleriOku(ofd.FileName);

                if (dersler.Count == 0)
                {
                    MessageBox.Show("Excel dosyasında uygun ders bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VeritabaninaKaydetDersler(); // Veritabanına kaydet
            }
        }

        private List<Ders> ExceldenDersleriOku(string dosyaYolu)
        {
            List<Ders> okunanDersler = new List<Ders>();
            FileInfo file = new FileInfo(dosyaYolu);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int satirSayisi = ws.Dimension.Rows;
                string aktifSinif = "";

                for (int i = 1; i <= satirSayisi; i++)
                {
                    string colA = ws.Cells[i, 1].Text.Trim();
                    string colB = ws.Cells[i, 2].Text.Trim();
                    string colC = ws.Cells[i, 3].Text.Trim();

                    if (string.IsNullOrEmpty(colA) && string.IsNullOrEmpty(colB) && string.IsNullOrEmpty(colC))
                        continue;

                    if (colA.Contains("Sınıf") || colA.Contains("SEÇ"))
                    {
                        aktifSinif = colA;
                        continue;
                    }

                    if (colA.Contains("DERS KODU") || colB.Contains("DERSİN ADI"))
                        continue;

                    if (!string.IsNullOrEmpty(colA))
                    {
                        // Veritabanından bölüm bilgisini al
                        string bolum = VeritabanindanDersBolumunuGetir(colA);
                        
                        okunanDersler.Add(new Ders
                        {
                            Sinif = aktifSinif,
                            Kod = colA,
                            Ad = colB,
                            OgretimElemani = colC,
                            Bolum = bolum
                        });
                    }
                }
            }

            return okunanDersler;
        }

        private string VeritabanindanDersBolumunuGetir(string dersKodu)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT bolum FROM dersler WHERE kod = @kod LIMIT 1";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", dersKodu);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString() ?? _bolum; // Eğer bulunamazsa _bolum kullan
                }
            }
        }

        private string VeritabanindanOgrenciBolumunuGetir(string ogrenciNo)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT bolum FROM ogrenciler WHERE ogrenciNo = @ogrenciNo LIMIT 1";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString() ?? _bolum; // Eğer bulunamazsa _bolum kullan
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            button4.Visible = _bolum.ToLower() == "admin";

            // Sadece admin ise combobox göster ve doldur
            if (_bolum.ToLower() == "admin")
            {
                comboBox1.Visible = true;
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Bilgisayar Müh.");
                comboBox1.Items.Add("Yazılım Müh.");
                comboBox1.Items.Add("Elektrik Müh.");
                comboBox1.Items.Add("Elektronik Müh.");
                comboBox1.Items.Add("İnşaat Müh.");
                comboBox1.SelectedIndex = 0;
            }
            else
            {
                comboBox1.Visible = false;
            }

            // Form boyutlandırma olaylarını ayarla
            this.Resize += Form2_Resize;
            this.Load += Form2_LoadComplete;

            dersler = VeritabanindanDersleriGetir();
            ogrenciler = VeritabanindanOgrencileriGetir();
        }

        private void Form2_LoadComplete(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void Form2_Resize(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void ArrangeControls()
        {
            // Form boyutuna göre kontrolleri yeniden düzenle
            int padding = 20;
            int buttonWidth = 250;
            int buttonHeight = 100;
            int spacing = 20;

            // Sol sütun (Derslik Menü ve Kordinatör Ekle)
            button1.Location = new Point(padding, padding + 100);
            button1.Size = new Size(buttonWidth, this.ClientSize.Height - 200 - padding);

            button4.Location = new Point(padding, this.ClientSize.Height - buttonHeight - padding);
            button4.Size = new Size(buttonWidth, buttonHeight);

            // Sağ sütun (Diğer butonlar)
            int rightColumnX = this.ClientSize.Width - buttonWidth - padding;
            int rightColumnY = padding + 100;

            comboBox1.Location = new Point(rightColumnX, padding + 50);
            comboBox1.Size = new Size(buttonWidth, 30);

            button2.Location = new Point(rightColumnX, rightColumnY);
            button2.Size = new Size(buttonWidth, buttonHeight);

            button3.Location = new Point(rightColumnX, rightColumnY + buttonHeight + spacing);
            button3.Size = new Size(buttonWidth, buttonHeight);

            button5.Location = new Point(rightColumnX, this.ClientSize.Height - buttonHeight - padding);
            button5.Size = new Size(buttonWidth, buttonHeight);
        }

        // Seçili bölümü almak için yardımcı fonksiyon
        private string GetSeciliBolum()
        {
            if (_bolum.ToLower() == "admin" && comboBox1.SelectedItem != null)
                return comboBox1.SelectedItem.ToString();
            return _bolum;
        }

        private void VeritabaninaKaydetDersler()
        {
            string seciliBolum = GetSeciliBolum();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmdDelete = new MySqlCommand("DELETE FROM dersler WHERE bolum = @bolum", conn))
                {
                    cmdDelete.Parameters.AddWithValue("@bolum", seciliBolum);
                    cmdDelete.ExecuteNonQuery();
                }
                foreach (var ders in dersler)
                {
                    string insertQuery = "INSERT INTO dersler (sinif, kod, ad, ogretimElemani, bolum) VALUES (@sinif, @kod, @ad, @ogretimElemani, @bolum)";
                    using (var cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@sinif", ders.Sinif);
                        cmd.Parameters.AddWithValue("@kod", ders.Kod);
                        cmd.Parameters.AddWithValue("@ad", ders.Ad);
                        cmd.Parameters.AddWithValue("@ogretimElemani", ders.OgretimElemani);
                        cmd.Parameters.AddWithValue("@bolum", seciliBolum);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void VeritabaninaKaydetOgrenciler()
        {
            string seciliBolum = GetSeciliBolum();
            List<string> eklenemeyenOgrenciler = new List<string>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Sadece seçili bölümdeki öğrenciler silinir
                using (var cmdDelete = new MySqlCommand("DELETE FROM ogrenciler WHERE bolum = @bolum", conn))
                {
                    cmdDelete.Parameters.AddWithValue("@bolum", seciliBolum);
                    cmdDelete.ExecuteNonQuery();
                }
                foreach (var ogr in ogrenciler)
                {
                    // Aynı öğrenci başka bir bölümde var mı kontrol et
                    string checkQuery = @"SELECT COUNT(*) FROM ogrenciler WHERE ogrenciNo = @ogrenciNo AND bolum <> @bolum";
                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@ogrenciNo", ogr.OgrenciNo);
                        checkCmd.Parameters.AddWithValue("@bolum", seciliBolum);
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            eklenemeyenOgrenciler.Add(ogr.OgrenciNo);
                            continue; // Başka bölümde varsa ekleme
                        }
                    }

                    foreach (var dersKod in ogr.AldigiDersler)
                    {
                        string insertQuery = @"
                    INSERT INTO ogrenciler (ogrenciNo, adSoyad, sinif, ders, bolum)
                    VALUES (@ogrenciNo, @adSoyad, @sinif, @ders, @bolum)";
                        using (var cmd = new MySqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ogrenciNo", ogr.OgrenciNo);
                            cmd.Parameters.AddWithValue("@adSoyad", ogr.AdSoyad);
                            cmd.Parameters.AddWithValue("@sinif", ogr.Sinif);
                            cmd.Parameters.AddWithValue("@ders", dersKod);
                            cmd.Parameters.AddWithValue("@bolum", seciliBolum);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            if (eklenemeyenOgrenciler.Count > 0)
            {
                MessageBox.Show(
                    "Aşağıdaki öğrenci numaraları başka bir bölümde kayıtlı olduğu için eklenmedi:\n" +
                    string.Join(", ", eklenemeyenOgrenciler),
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // 🔽 Veritabanından dersleri oku
        private List<Ders> VeritabanindanDersleriGetir()
        {
            var list = new List<Ders>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT sinif, kod, ad, ogretimElemani, bolum FROM dersler";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Ders
                        {
                            Sinif = reader["sinif"].ToString(),
                            Kod = reader["kod"].ToString(),
                            Ad = reader["ad"].ToString(),
                            OgretimElemani = reader["ogretimElemani"].ToString(),
                            Bolum = reader["bolum"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        private List<Ogrenci> VeritabanindanOgrencileriGetir()
        {
            var list = new List<Ogrenci>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ogrenciNo, adSoyad, sinif, ders, bolum FROM ogrenciler";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ogrNo = reader["ogrenciNo"].ToString();
                        string adSoyad = reader["adSoyad"].ToString();
                        string sinif = reader["sinif"].ToString();
                        string dersKod = reader["ders"].ToString();
                        string bolum = reader["bolum"].ToString();

                        var ogr = list.FirstOrDefault(o => o.OgrenciNo == ogrNo);
                        if (ogr == null)
                        {
                            ogr = new Ogrenci
                            {
                                OgrenciNo = ogrNo,
                                AdSoyad = adSoyad,
                                Sinif = sinif,
                                Bolum = bolum
                            };
                            list.Add(ogr);
                        }

                        if (!ogr.AldigiDersler.Contains(dersKod))
                            ogr.AldigiDersler.Add(dersKod);
                    }
                }
            }
            return list;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 eklemeFormu = new Form3();
            eklemeFormu.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Excel Dosyaları|*.xlsx;*.xls",
                    Title = "Ders ve Öğrenci Listesi Seç"
                };

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ogrenciler.Clear();
                string dosyaYolu = openFileDialog.FileName;

                using (var package = new ExcelPackage(new FileInfo(dosyaYolu)))
                {
                    var ws = package.Workbook.Worksheets.First();
                    int rowCount = ws.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        string ogrNo = ws.Cells[row, 1].Text.Trim();
                        string adSoyad = ws.Cells[row, 2].Text.Trim();
                        string sinif = ws.Cells[row, 3].Text.Trim();
                        string dersKod = ws.Cells[row, 4].Text.Trim();

                        if (string.IsNullOrEmpty(ogrNo) || string.IsNullOrEmpty(dersKod))
                            continue;

                        var ogrenci = ogrenciler.FirstOrDefault(o => o.OgrenciNo == ogrNo);
                        if (ogrenci == null)
                        {
                            // Veritabanından öğrenci bölüm bilgisini al
                            string bolum = VeritabanindanOgrenciBolumunuGetir(ogrNo);
                            
                            ogrenci = new Ogrenci
                            {
                                OgrenciNo = ogrNo,
                                AdSoyad = adSoyad,
                                Sinif = sinif,
                                Bolum = bolum
                            };
                            ogrenciler.Add(ogrenci);
                        }

                        if (!ogrenci.AldigiDersler.Contains(dersKod))
                            ogrenci.AldigiDersler.Add(dersKod);
                    }
                }

                VeritabaninaKaydetOgrenciler();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel dosyası okunurken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DersListesiYukle2 dersListesi2Form = new DersListesiYukle2(dersler, ogrenciler, _bolum);
            dersListesi2Form.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    public class Ders
    {
        public string Sinif { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string OgretimElemani { get; set; }
        public string Bolum { get; set; }
        public bool? SinavVarMi { get; set; } = true;
        public int? SinavSuresi { get; set; }
        public DateTime? SinavZamani { get; set; }

        public List<string> SinavYeriList { get; set; } = new List<string>();

        public string SinavYeri
        {
            get => string.Join(", ", SinavYeriList);
            set
            {
                    SinavYeriList = value.Split(',').Select(x => x.Trim()).ToList();
            }
        }
    }


    public class Ogrenci
    {
        public string OgrenciNo { get; set; }
        public string AdSoyad { get; set; }
        public string Sinif { get; set; }
        public string Bolum { get; set; }
        public List<string> AldigiDersler { get; set; } = new List<string>();
    }

    public class Derslik
    {
        public string BolumAdi { get; set; }
        public string DerslikKodu { get; set; }
        public string DerslikAdi { get; set; }

        public int Kapasite { get; set; }
        public int KapasiteEn { get; set; }
        public int KapasiteBoy { get; set; }
    }

}
