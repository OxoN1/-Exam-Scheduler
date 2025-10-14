using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SinavSistem
{
    public partial class ProgramGoruntuleme : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ders> _dersler;
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=12345;";
        public string _baslangic { get; set; }
        public string _bekleme { get; set; }
        public string _bitis { get; set; }
        public bool _ayni { get; set; }

        public ProgramGoruntuleme(
            List<Ders> dersler,
            List<Ogrenci> ogrenciler,
            string bolum,
            string baslangic,
            string bekleme,
            bool ayni,
            string bitis)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;
            _baslangic = baslangic;
            _bekleme = bekleme;
            _ayni = ayni;
            _bitis = bitis;
        }

        private void ProgramGoruntuleme_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            // DataGridView kolonları
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ders", DataPropertyName = "Ad", Width = 200 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kod", DataPropertyName = "Kod", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınıf", DataPropertyName = "Sinif", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öğr. Sayısı", DataPropertyName = "OgrenciSayisi", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Derslikler", DataPropertyName = "SinavYeri", Width = 250 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlangıç", DataPropertyName = "SinavBaslangic", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Bitiş", DataPropertyName = "SinavBitis", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", DataPropertyName = "Durum", Width = 120 });

            TimeSpan baslangicSaat = TimeSpan.Parse(_baslangic);
            TimeSpan gunSonu = TimeSpan.Parse(_bitis);
            DateTime currentTime = GetNextMonday(DateTime.Today).Date + baslangicSaat;

            List<Tuple<DateTime, DateTime>> bloklar = new List<Tuple<DateTime, DateTime>>();
            var derslikler = GetDerslikler(_bolum);

            // Derslik kontrolü
            if (derslikler == null || derslikler.Count == 0)
            {
                MessageBox.Show(
                    $"HATA: '{_bolum}' için derslik bulunamadı!\n\n" +
                    $"Veritabanında 'derslik' tablosunda kayıt olduğundan emin olun.",
                    "Derslik Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 1️⃣ Sınav tarihi belirlenmiş dersler
            foreach (var ders in _dersler.Where(d => d.SinavVarMi != false && d.SinavZamani.HasValue))
            {
                DateTime baslangic = ders.SinavZamani.Value;
                DateTime bitis = baslangic.AddMinutes(ders.SinavSuresi ?? 60);
                bloklar.Add(Tuple.Create(baslangic, bitis));

                // Akıllı derslik ataması
                var atamaSonucu = AkilliDerslikAtama(ders, derslikler, baslangic);
                GrideSatirEkle(ders, baslangic, bitis, atamaSonucu);
            }

            // 2️⃣ Sınav saati belirlenmemiş dersler
            var gruplar = _dersler
                .Where(d => d.SinavVarMi != false && (!d.SinavZamani.HasValue || d.SinavZamani.Value == DateTime.MinValue))
                .GroupBy(d => d.Sinif)
                .ToDictionary(g => g.Key, g => new Queue<Ders>(g));

            while (gruplar.Values.Any(q => q.Count > 0))
            {
                foreach (var grup in gruplar.Values.ToList())
                {
                    if (grup.Count == 0) continue;

                    Ders ders = grup.Dequeue();
                    int sure = ders.SinavSuresi ?? 60;
                    DateTime baslangic = currentTime;
                    DateTime bitis = baslangic.AddMinutes(sure);

                    // Gün sonu kontrolü
                    if (bitis.TimeOfDay > gunSonu)
                    {
                        baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                        bitis = baslangic.AddMinutes(sure);
                    }

                    // Çakışma kontrolü
                    while (bloklar.Any(b => (baslangic < b.Item2 && bitis > b.Item1)))
                    {
                        baslangic = bloklar
                            .Where(b => baslangic < b.Item2)
                            .Max(b => b.Item2)
                            .AddMinutes(int.Parse(_bekleme));

                        bitis = baslangic.AddMinutes(sure);

                        if (bitis.TimeOfDay > gunSonu)
                        {
                            baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                            bitis = baslangic.AddMinutes(sure);
                        }
                    }

                    bloklar.Add(Tuple.Create(baslangic, bitis));
                    ders.SinavZamani = baslangic;

                    // Akıllı derslik ataması
                    var atamaSonucu = AkilliDerslikAtama(ders, derslikler, baslangic);
                    GrideSatirEkle(ders, baslangic, bitis, atamaSonucu);

                    currentTime = bitis.AddMinutes(int.Parse(_bekleme));
                    if (currentTime.TimeOfDay > gunSonu)
                        currentTime = currentTime.AddDays(1).Date + baslangicSaat;
                }
            }
        }

        /// <summary>
        /// Akıllı derslik atama algoritması
        /// </summary>
        private DerslikAtamaResult AkilliDerslikAtama(Ders ders, List<Derslik> tumDerslikler, DateTime sinavZamani)
        {
            var result = new DerslikAtamaResult();

            // 🔍 DETAYLI TEST - Bu dersi kaç öğrenci alıyor?
            int testSayac = 0;
            var testOgrenciler = new List<string>();

            foreach (var ogr in _ogrenciler)
            {
                if (ogr.AldigiDersler == null)
                {
                    continue;
                }

                foreach (var aldigi in ogr.AldigiDersler)
                {
                    if (aldigi != null && aldigi.Trim().Equals(ders.Kod?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        testSayac++;
                        testOgrenciler.Add(ogr.OgrenciNo);
                        break; // Bu öğrenci için yeter
                    }
                }
            }

            // İlk 3 ders için test sonucu göster
            if (_dersler.IndexOf(ders) < 3)
            {
                string mesaj = $"TEST SONUCU\n\n" +
                    $"Ders: {ders.Kod} - {ders.Ad}\n" +
                    $"Bu dersi alan öğrenci: {testSayac}\n\n";

                if (testSayac > 0)
                {
                    mesaj += $"İlk 5 öğrenci:\n{string.Join(", ", testOgrenciler.Take(5))}";
                }
                else
                {
                    mesaj += "Hiçbir öğrenci bu dersi almıyor!";
                }

                MessageBox.Show(mesaj, "Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            result.OgrenciSayisi = testSayac;

            if (result.OgrenciSayisi == 0)
            {
                result.Durum = "✓ Öğrenci yok";
                ders.SinavYeriList = new List<string>();
                return result;
            }

            // Aynı saatte kullanılan derslikleri bul
            var ayniZamandakiDersler = _dersler
                .Where(d => d != ders &&
                       d.SinavZamani.HasValue &&
                       d.SinavZamani.Value == sinavZamani &&
                       d.SinavYeriList != null &&
                       d.SinavYeriList.Count > 0)
                .ToList();

            var kullanilanDerslikKodlari = ayniZamandakiDersler
                .SelectMany(d => d.SinavYeriList)
                .Where(kod => !string.IsNullOrWhiteSpace(kod))
                .Select(kod => kod.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Kullanılabilir derslikleri filtrele ve kapasiteye göre sırala
            var kullanilabilirDerslikler = tumDerslikler
                .Where(dl => !kullanilanDerslikKodlari.Contains(dl.DerslikKodu))
                .OrderByDescending(dl => dl.Kapasite)
                .ToList();

            // Eğer hiç kullanılabilir derslik yoksa
            if (kullanilabilirDerslikler.Count == 0)
            {
                result.Durum = "⚠ Derslik yok";
                result.YeterliKapasite = false;
                ders.SinavYeriList = new List<string>();

                MessageBox.Show(
                    $"UYARI: {ders.Kod} - {ders.Ad}\n\n" +
                    $"Bu saat için kullanılabilir derslik kalmadı!\n" +
                    $"Sınav Saati: {sinavZamani:dd.MM.yyyy HH:mm}\n\n" +
                    $"Lütfen sınav saatini değiştirin veya paralel sınav sayısını azaltın.",
                    "Derslik Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return result;
            }

            // Manuel atanmış derslikler varsa
            List<string> atananDerslikler = new List<string>();
            int kalanOgrenci = result.OgrenciSayisi;
            bool manuelAtamaVar = ders.SinavYeriList != null && ders.SinavYeriList.Count > 0;

            if (manuelAtamaVar)
            {
                // Manuel atanmış derslikleri hesaba kat
                foreach (var manuelDerslikKodu in ders.SinavYeriList.ToList())
                {
                    if (string.IsNullOrWhiteSpace(manuelDerslikKodu)) continue;

                    var derslik = tumDerslikler.FirstOrDefault(d =>
                        d.DerslikKodu.Trim().Equals(manuelDerslikKodu.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (derslik != null)
                    {
                        atananDerslikler.Add(derslik.DerslikKodu);
                        int atanacakSayi = Math.Min(kalanOgrenci, derslik.Kapasite);

                        result.AtananDerslikDetay.Add(new DerslikDetay
                        {
                            DerslikKodu = derslik.DerslikKodu,
                            DerslikAdi = derslik.DerslikAdi,
                            Kapasite = derslik.Kapasite,
                            AtananOgrenci = atanacakSayi
                        });

                        kalanOgrenci -= atanacakSayi;
                    }
                }

                // Manuel atamada eksik varsa otomatik tamamla
                if (kalanOgrenci > 0)
                {
                    foreach (var derslik in kullanilabilirDerslikler)
                    {
                        if (kalanOgrenci <= 0) break;
                        if (atananDerslikler.Any(a => a.Equals(derslik.DerslikKodu, StringComparison.OrdinalIgnoreCase)))
                            continue;

                        atananDerslikler.Add(derslik.DerslikKodu);
                        int atanacakSayi = Math.Min(kalanOgrenci, derslik.Kapasite);

                        result.AtananDerslikDetay.Add(new DerslikDetay
                        {
                            DerslikKodu = derslik.DerslikKodu,
                            DerslikAdi = derslik.DerslikAdi,
                            Kapasite = derslik.Kapasite,
                            AtananOgrenci = atanacakSayi
                        });

                        kalanOgrenci -= atanacakSayi;
                    }
                }

                ders.SinavYeriList = atananDerslikler;
            }
            else
            {
                // Manuel atama yok, tamamen otomatik ata
                foreach (var derslik in kullanilabilirDerslikler)
                {
                    if (kalanOgrenci <= 0) break;

                    atananDerslikler.Add(derslik.DerslikKodu);
                    int atanacakSayi = Math.Min(kalanOgrenci, derslik.Kapasite);

                    result.AtananDerslikDetay.Add(new DerslikDetay
                    {
                        DerslikKodu = derslik.DerslikKodu,
                        DerslikAdi = derslik.DerslikAdi,
                        Kapasite = derslik.Kapasite,
                        AtananOgrenci = atanacakSayi
                    });

                    kalanOgrenci -= atanacakSayi;
                }

                ders.SinavYeriList = atananDerslikler;
            }

            // Durum kontrolü
            result.ToplamAtananKapasite = result.AtananDerslikDetay.Sum(d => d.AtananOgrenci);

            if (kalanOgrenci > 0)
            {
                result.Durum = $"⚠ Yetersiz ({kalanOgrenci})";
                result.YeterliKapasite = false;

                MessageBox.Show(
                    $"UYARI: {ders.Kod} - {ders.Ad}\n\n" +
                    $"Toplam Öğrenci: {result.OgrenciSayisi}\n" +
                    $"Atanan Kapasite: {result.ToplamAtananKapasite}\n" +
                    $"Yetersiz: {kalanOgrenci} öğrenci için yer yok!\n\n" +
                    $"Atanan Derslikler:\n{string.Join("\n", result.AtananDerslikDetay.Select(d => $"  • {d.DerslikKodu}: {d.AtananOgrenci}/{d.Kapasite}"))}\n\n" +
                    $"Lütfen ek derslik ekleyin veya sınav saatini değiştirin.",
                    "Kapasite Yetersiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                result.Durum = "✓ Tamam";
                result.YeterliKapasite = true;
            }

            return result;
        }

        private void GrideSatirEkle(Ders ders, DateTime baslangic, DateTime bitis, DerslikAtamaResult atamaSonucu)
        {
            // Derslik detaylarını formatla
            string derslikBilgisi = string.Join(", ",
                atamaSonucu.AtananDerslikDetay.Select(d =>
                    $"{d.DerslikKodu} ({d.AtananOgrenci}/{d.Kapasite})"));

            if (string.IsNullOrEmpty(derslikBilgisi))
                derslikBilgisi = "-";

            dataGridView1.Rows.Add(
                ders.Ad,
                ders.Kod,
                ders.Sinif,
                atamaSonucu.OgrenciSayisi,
                derslikBilgisi,
                baslangic.ToString("dd.MM.yyyy HH:mm"),
                bitis.ToString("dd.MM.yyyy HH:mm"),
                atamaSonucu.Durum
            );

            // Yetersiz kapasitesi olan satırları vurgula
            if (!atamaSonucu.YeterliKapasite)
            {
                var row = dataGridView1.Rows[dataGridView1.Rows.Count - 1];
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
            }
        }

        private DateTime GetNextMonday(DateTime start)
        {
            int daysToAdd = ((int)DayOfWeek.Monday - (int)start.DayOfWeek + 7) % 7;
            return start.AddDays(daysToAdd);
        }

        private List<Derslik> GetDerslikler(string bolum)
        {
            var derslikler = new List<Derslik>();
            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Admin ise tüm derslikleri getir, değilse sadece o bölümün dersliklerini
                    string query;
                    if (bolum.Equals("admin", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi 
                                FROM derslik 
                                ORDER BY derslik_kapasitesi DESC";
                    }
                    else
                    {
                        query = @"SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi 
                                FROM derslik 
                                WHERE bolum_adi = @bolum 
                                ORDER BY derslik_kapasitesi DESC";
                    }

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (!bolum.Equals("admin", StringComparison.OrdinalIgnoreCase))
                        {
                            cmd.Parameters.AddWithValue("@bolum", bolum);
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int kapasite = Convert.ToInt32(reader["derslik_kapasitesi"]);

                                derslikler.Add(new Derslik
                                {
                                    BolumAdi = reader["bolum_adi"].ToString(),
                                    DerslikKodu = reader["derslik_kodu"].ToString(),
                                    DerslikAdi = reader["derslik_adi"].ToString(),
                                    Kapasite = kapasite
                                });
                            }
                        }
                    }

                    // Debug bilgisi - ilk çalıştırmada göster
                    if (derslikler.Count == 0)
                    {
                        MessageBox.Show(
                            $"'{bolum}' için hiç derslik bulunamadı!\n\n" +
                            $"Veritabanında derslik kaydı var mı kontrol edin.",
                            "Derslik Bulunamadı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Derslik veritabanı hatası:\n{ex.Message}\n\n" +
                        $"Bölüm: {bolum}\n\n" +
                        $"SQL sorgusunda bir sorun olabilir.",
                        "Veritabanı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            return derslikler;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        // Yardımcı sınıflar
        private class DerslikAtamaResult
        {
            public int OgrenciSayisi { get; set; }
            public int ToplamAtananKapasite { get; set; }
            public bool YeterliKapasite { get; set; } = true;
            public string Durum { get; set; }
            public List<DerslikDetay> AtananDerslikDetay { get; set; } = new List<DerslikDetay>();
        }

        private class DerslikDetay
        {
            public string DerslikKodu { get; set; }
            public string DerslikAdi { get; set; }
            public int Kapasite { get; set; }
            public int AtananOgrenci { get; set; }
        }
    }
}