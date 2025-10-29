using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;


namespace SinavSistem
{
    public partial class ProgramGoruntuleme : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ders> _dersler;
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        public string _baslangic { get; set; }
        public string _bekleme { get; set; }
        public string _bitis { get; set; }
        public bool _ayni { get; set; }

        private string _sinavTur; // Yeni alan
        private List<DayOfWeek> _secilenGunler; // Seçilen günler
        private DateTime _programBaslangicTarihi;
        private DateTime _programBitisTarihi;

        private class RowInfo
        {
            public Ders Ders { get; set; }
            public DateTime Baslangic { get; set; }
        }

        // Yapıcıya sinavTur ve secilenGunler parametresi eklendi
        public ProgramGoruntuleme(
            List<Ders> dersler,
            List<Ogrenci> ogrenciler,
            string bolum,
            string baslangic,
            string bekleme,
            bool ayni,
            string bitis,
            string sinavTur,
            List<DayOfWeek> secilenGunler,
            DateTime programBaslangicTarihi,
            DateTime programBitisTarihi)
        {
            InitializeComponent();

            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;
            _baslangic = baslangic;
            _bekleme = bekleme;
            _ayni = ayni;
            _bitis = bitis;
            _sinavTur = sinavTur;
            _secilenGunler = secilenGunler;
            _programBaslangicTarihi = programBaslangicTarihi.Date;
            _programBitisTarihi = programBitisTarihi.Date;
        }

        private void ProgramGoruntuleme_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.AllowUserToAddRows = false; // Yeni boş satır oluşmasını engelle
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form boyutlandırma olaylarını ayarla
            this.Resize += ProgramGoruntuleme_Resize;

            // DataGridView kolonları (Sınav Türü eklendi)
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ders", DataPropertyName = "Ad", Width = 200 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınav Türü", DataPropertyName = "SinavTur", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kod", DataPropertyName = "Kod", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınıf", DataPropertyName = "Sinif", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öğr. Sayısı", DataPropertyName = "OgrenciSayisi", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Derslikler", DataPropertyName = "SinavYeri", Width = 250 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlangıç", DataPropertyName = "SinavBaslangic", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Bitiş", DataPropertyName = "SinavBitis", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", DataPropertyName = "Durum", Width = 120 });

            TimeSpan baslangicSaat = TimeSpan.Parse(_baslangic);
            TimeSpan gunSonu = TimeSpan.Parse(_bitis);
            DateTime currentTime = _programBaslangicTarihi.Date + baslangicSaat;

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
                .GroupBy(d => string.IsNullOrWhiteSpace(d.Sinif) ? "(Sinif Yok)" : d.Sinif)
                .ToDictionary(g => g.Key, g => new Queue<Ders>(g));

            while (gruplar.Values.Any(q => q.Count > 0))
            {
                int sure = 60; // Varsayılan süre
                string sonIslenenSinif = null; // Son işlenen sınıfı takip et
                
                foreach (var kvp in gruplar.ToList())
                {
                    string sinif = kvp.Key;
                    var grup = kvp.Value;
                    
                    if (grup.Count == 0) continue;
                    if (currentTime.Date > _programBitisTarihi)
                    {
                        MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Aynı saatte aynı sınıfın arka arkaya gelmesini engelle (_ayni=false durumunda)
                    if (!_ayni && sonIslenenSinif != null && sinif == sonIslenenSinif)
                    {
                        continue; // Bu dersi atla, başka gruptan ders varsa onu al
                    }

                    Ders ders = grup.Dequeue();
                    string buSinif = sinif; // Bu sınıfı not et
                    sure = ders.SinavSuresi ?? 60;
                    DateTime baslangic = currentTime;
                    DateTime bitis = baslangic.AddMinutes(sure);

                    // Gün sonu kontrolü
                    if (bitis.TimeOfDay > gunSonu)
                    {
                        baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                        bitis = baslangic.AddMinutes(sure);
                    }

                    // Başlangıç tarihi aralığı kontrolü
                    if (baslangic.Date < _programBaslangicTarihi)
                    {
                        baslangic = _programBaslangicTarihi.Date + baslangicSaat;
                        bitis = baslangic.AddMinutes(sure);
                    }

                    // Seçilen günlere ait kontrol - eğer bugün seçilmemişse sonraki seçilen güne geç
                    while (_secilenGunler != null && !_secilenGunler.Contains(baslangic.DayOfWeek))
                    {
                        baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                        bitis = baslangic.AddMinutes(sure);
                        
                        // Gün sonu kontrolünü de yap
                        if (bitis.TimeOfDay > gunSonu)
                        {
                            baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                            bitis = baslangic.AddMinutes(sure);
                        }
                        if (baslangic.Date > _programBitisTarihi)
                        {
                            MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Çakışma kontrolü - sadece _ayni true ise (checkbox işaretli ise)
                    if (_ayni)
                    {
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
                            
                            // Seçilen günlere ait kontrol
                            while (_secilenGunler != null && !_secilenGunler.Contains(baslangic.DayOfWeek))
                            {
                                baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                                bitis = baslangic.AddMinutes(sure);
                                
                                if (bitis.TimeOfDay > gunSonu)
                                {
                                    baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                                    bitis = baslangic.AddMinutes(sure);
                                }
                                if (baslangic.Date > _programBitisTarihi)
                                {
                                    MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                            if (baslangic.Date > _programBitisTarihi)
                            {
                                MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    bloklar.Add(Tuple.Create(baslangic, bitis));
                    ders.SinavZamani = baslangic;

                    // Akıllı derslik ataması
                    var atamaSonucu = AkilliDerslikAtama(ders, derslikler, baslangic);
                    
                    // Derslik kalmadıysa veya kapasite yetersizse, dersi tekrar kuyruğa geri ekle ve bu saati atla
                    bool derslikYetersiz = atamaSonucu.Durum == "⚠ Derslik yok" || atamaSonucu.Durum.StartsWith("⚠ Yetersiz");
                    
                    if (derslikYetersiz && !_ayni)
                    {
                        // _ayni false ise: Tüm derslikler dolana kadar aynı saatte yerleştir, dolunca sonraki saate geç
                        grup.Enqueue(ders);
                        bloklar.RemoveAt(bloklar.Count - 1);
                        ders.SinavZamani = null;
                        ders.SinavYeriList = null; // Derslik listesini temizle ki sonraki seferde doğru kontrol edilebilsin
                        break;
                    }
                    else if (derslikYetersiz && _ayni)
                    {
                        // _ayni true ise: Kapasite yetersizliğinde sonraki saate geç
                        grup.Enqueue(ders);
                        bloklar.RemoveAt(bloklar.Count - 1);
                        ders.SinavZamani = null;
                        ders.SinavYeriList = null; // Derslik listesini temizle ki sonraki seferde doğru kontrol edilebilsin
                        continue;
                    }
                    
                    GrideSatirEkle(ders, baslangic, bitis, atamaSonucu);
                    sonIslenenSinif = buSinif; // Başarıyla yerleştirildi, sınıfı işaretle

                    // currentTime'ı sadece _ayni true ise güncelle (çakışma kontrolü varsa)
                    // _ayni false ise aynı saatte birden fazla sınav yerleştirilebilir
                    if (_ayni)
                    {
                        currentTime = bitis.AddMinutes(int.Parse(_bekleme));
                        if (currentTime.TimeOfDay > gunSonu)
                            currentTime = currentTime.AddDays(1).Date + baslangicSaat;
                        
                        // Seçilen günlere ait kontrol - currentTime güncellemesinde
                        while (_secilenGunler != null && !_secilenGunler.Contains(currentTime.DayOfWeek))
                        {
                            currentTime = currentTime.AddDays(1).Date + baslangicSaat;
                        }
                        if (currentTime.Date > _programBitisTarihi)
                        {
                            MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Tek tıklamada detay form aç (handler bir kez eklenir)
                    dataGridView1.CellClick -= dataGridView1_CellClick;
                    dataGridView1.CellClick += dataGridView1_CellClick;
                }
                
                // _ayni false ise (çakışma kontrolü kapalı), tüm gruplar için aynı zamanı kullan
                // Derslik kalmadıysa veya normal ilerleme varsa sonraki zaman dilimine geç
                if (!_ayni)
                {
                    currentTime = currentTime.AddMinutes(sure + int.Parse(_bekleme));
                    if (currentTime.TimeOfDay > gunSonu)
                        currentTime = currentTime.AddDays(1).Date + baslangicSaat;
                    
                    // Seçilen günlere ait kontrol - currentTime güncellemesinde (_ayni=false durumu)
                    while (_secilenGunler != null && !_secilenGunler.Contains(currentTime.DayOfWeek))
                    {
                        currentTime = currentTime.AddDays(1).Date + baslangicSaat;
                    }
                    if (currentTime.Date > _programBitisTarihi)
                    {
                        MessageBox.Show("Bitiş tarihinden sonra sınav yerleştirilemez. Kalan dersler programa eklenemedi.", "Tarih Aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Akıllı derslik atama algoritması
        /// </summary>
        private DerslikAtamaResult AkilliDerslikAtama(Ders ders, List<Derslik> tumDerslikler, DateTime sinavZamani)
        {
            var result = new DerslikAtamaResult();

            // Ders kodu kontrolü
            if (string.IsNullOrWhiteSpace(ders.Kod))
            {
                result.OgrenciSayisi = 0;
                result.Durum = "⚠ Ders kodu yok";
                ders.SinavYeriList = new List<string>();
                return result;
            }

            // BU DERSİ ALAN ÖĞRENCİLERİ BUL - SADECE KOD EŞLEŞMESİ (tam eşleşme)
            List<Ogrenci> dersiAlanOgrenciler = new List<Ogrenci>();

            string dersKod = ders.Kod ?? string.Empty;

            foreach (var ogrenci in _ogrenciler)
            {
                if (ogrenci.AldigiDersler == null || ogrenci.AldigiDersler.Count == 0)
                    continue;

                if (ogrenci.AldigiDersler.Contains(dersKod))
                {
                    dersiAlanOgrenciler.Add(ogrenci);
                }
            }

            result.OgrenciSayisi = dersiAlanOgrenciler.Count;

            // Debug bildirimi kaldırıldı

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

            // Kullanılabilir derslikleri filtrele ve öncelikli sırala
            var kullanilabilirDerslikler = tumDerslikler
                .Where(dl => !kullanilanDerslikKodlari.Contains(dl.DerslikKodu?.Trim() ?? ""))
                .OrderByDescending(dl => dl.BolumAdi == ders.Bolum) // Önce aynı bölümün derslikleri
                .ThenByDescending(dl => dl.Kapasite) // Sonra kapasiteye göre
                .ToList();

            // Debug: Ders bölümü ve derslik önceliklerini göster
            var ayniBolumDerslikler = kullanilabilirDerslikler.Where(dl => dl.BolumAdi == ders.Bolum).ToList();
            var farkliBolumDerslikler = kullanilabilirDerslikler.Where(dl => dl.BolumAdi != ders.Bolum).ToList();

            if (ayniBolumDerslikler.Any())
            {
                System.Diagnostics.Debug.WriteLine($"Ders: {ders.Kod} ({ders.Bolum}) - Aynı bölüm derslikleri: {string.Join(", ", ayniBolumDerslikler.Select(dl => $"{dl.DerslikAdi} ({dl.DerslikKodu})"))}");
            }
            if (farkliBolumDerslikler.Any())
            {
                System.Diagnostics.Debug.WriteLine($"Ders: {ders.Kod} ({ders.Bolum}) - Farklı bölüm derslikleri: {string.Join(", ", farkliBolumDerslikler.Select(dl => $"{dl.DerslikAdi} ({dl.DerslikKodu})"))}");
            }

            // Eğer hiç kullanılabilir derslik yoksa
            if (kullanilabilirDerslikler.Count == 0)
            {
                result.Durum = "⚠ Derslik yok";
                result.YeterliKapasite = false;
                ders.SinavYeriList = new List<string>();

                // Uyarı vermeden sessizce döndür, sonraki saatte tekrar denesin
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

                // Manuel atamada eksik varsa otomatik tamamla (öncelikli sıralama ile)
                if (kalanOgrenci > 0)
                {
                    // Önce aynı bölümün dersliklerini, sonra diğerlerini dene
                    var oncelikliDerslikler = kullanilabilirDerslikler
                        .OrderByDescending(dl => dl.BolumAdi == ders.Bolum)
                        .ThenByDescending(dl => dl.Kapasite)
                        .ToList();

                    foreach (var derslik in oncelikliDerslikler)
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
                // Manuel atama yok, tamamen otomatik ata (öncelikli sıralama ile)
                // Kullanılabilir derslikler zaten öncelikli sıralanmış durumda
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
                
                // Uyarı vermeden devam et, mevcut kapasite kadar yerleştir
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
            // Derslik detaylarını formatla (derslik adı ile)
            string derslikBilgisi = string.Join(", ",
                atamaSonucu.AtananDerslikDetay.Select(d =>
                    $"{d.DerslikAdi} ({d.AtananOgrenci}/{d.Kapasite})"));

            if (string.IsNullOrEmpty(derslikBilgisi))
                derslikBilgisi = "-";

            // _sinavTur alanı satıra ekleniyor
            dataGridView1.Rows.Add(
                ders.Ad,
                _sinavTur,
                ders.Kod,
                ders.Sinif,
                atamaSonucu.OgrenciSayisi,
                derslikBilgisi,
                baslangic.ToString("dd.MM.yyyy HH:mm"),
                bitis.ToString("dd.MM.yyyy HH:mm"),
                atamaSonucu.Durum
            );

            // Satıra referans bilgisi ekle (ders ve başlangıç saati)
            var row = dataGridView1.Rows[dataGridView1.Rows.Count - 1];
            row.Tag = new RowInfo { Ders = ders, Baslangic = baslangic };

            // Yetersiz kapasitesi olan satırları vurgula
            if (!atamaSonucu.YeterliKapasite)
            {
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (e.RowIndex >= dataGridView1.Rows.Count) return;
            var column = dataGridView1.Columns[e.ColumnIndex];
            if (!string.Equals(column.HeaderText, "Derslikler", StringComparison.OrdinalIgnoreCase)) return;

            var row = dataGridView1.Rows[e.RowIndex];
            var info = row.Tag as RowInfo;
            if (info == null || info.Ders == null) return;
            if (info.Ders.SinavYeriList == null || info.Ders.SinavYeriList.Count == 0) return; // Derslik yoksa form açma

            var perRoom = HesaplaAtananOgrenciler(info.Ders, info.Baslangic);
            if (perRoom == null || perRoom.Count == 0) return;

            // Derslik detay haritası (KapasiteEn / KapasiteBoy için)
            var tumDerslikler = GetDerslikler(_bolum);
            var derslikHarita = tumDerslikler
                .GroupBy(d => d.DerslikKodu, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            using (var form = new AtananOgrencilerForm(info.Ders, perRoom, _ogrenciler, derslikHarita))
            {
                form.ShowDialog(this);
            }
        }

        // Dersliklere göre öğrenci atamasını sessizce yeniden hesapla
        private Dictionary<string, List<string>> HesaplaAtananOgrenciler(Ders ders, DateTime sinavZamani)
        {
            // 1) Bu dersi alan öğrencileri topla (tam eşleşme)
            var dersiAlanOgrenciler = new List<Ogrenci>();
            string dersKod = ders.Kod ?? string.Empty;
            foreach (var ogrenci in _ogrenciler)
            {
                if (ogrenci.AldigiDersler == null || ogrenci.AldigiDersler.Count == 0) continue;
                if (ogrenci.AldigiDersler.Contains(dersKod)) dersiAlanOgrenciler.Add(ogrenci);
            }

            // Öğrencileri deterministik sırala
            var siraliOgrenciler = dersiAlanOgrenciler
                .OrderBy(o => o.Sinif)
                .ThenBy(o => o.OgrenciNo)
                .ToList();

            // 2) Kullanılacak derslik listesi ve kapasiteleri
            var tumDerslikler = GetDerslikler(_bolum);
            var derslikKapasiteHaritasi = tumDerslikler
                .GroupBy(d => d.DerslikKodu, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Kapasite, StringComparer.OrdinalIgnoreCase);

            List<string> seciliDerslikler;
            if (ders.SinavYeriList != null && ders.SinavYeriList.Count > 0)
            {
                // Manuel/otomatik atanmış liste
                seciliDerslikler = ders.SinavYeriList.Where(k => !string.IsNullOrWhiteSpace(k)).ToList();
            }
            else
            {
                // Atama yapılmamışsa kapasiteye göre en büyükten sırala (sessiz mod)
                seciliDerslikler = tumDerslikler
                    .OrderByDescending(d => d.Kapasite)
                    .Select(d => d.DerslikKodu)
                    .ToList();
            }

            var sonuc = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            int index = 0;
            foreach (var kod in seciliDerslikler)
            {
                if (!derslikKapasiteHaritasi.TryGetValue(kod, out int kapasite) || kapasite <= 0)
                {
                    sonuc[kod] = new List<string>();
                    continue;
                }

                var liste = new List<string>();
                for (int i = 0; i < kapasite && index < siraliOgrenciler.Count; i++, index++)
                {
                    liste.Add(siraliOgrenciler[index].OgrenciNo);
                }
                sonuc[kod] = liste;
                if (index >= siraliOgrenciler.Count) break;
            }

            return sonuc;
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
                        query = @"SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi,
                                    enine_sira, boyuna_sira
                                    FROM derslik
                                    ORDER BY derslik_kapasitesi DESC";
                    }
                    else
                    {
                        query = @"SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi,
                                    enine_sira, boyuna_sira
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

                        var eklenenKodlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string derslikKodu = reader["derslik_kodu"].ToString();
                                
                                // Derslik kodu zaten eklenmişse atla (duplicate kontrolü)
                                if (eklenenKodlar.Contains(derslikKodu))
                                    continue;
                                
                                eklenenKodlar.Add(derslikKodu);
                                
                                int kapasite = Convert.ToInt32(reader["derslik_kapasitesi"]);
                                int kapasiteEn = reader["enine_sira"] == DBNull.Value ? 0 : Convert.ToInt32(reader["enine_sira"]);
                                int kapasiteBoy = reader["boyuna_sira"] == DBNull.Value ? 0 : Convert.ToInt32(reader["boyuna_sira"]);

                                derslikler.Add(new Derslik
                                {
                                    BolumAdi = reader["bolum_adi"].ToString(),
                                    DerslikKodu = derslikKodu,
                                    DerslikAdi = reader["derslik_adi"].ToString(),
                                    Kapasite = kapasite,
                                    KapasiteEn = kapasiteEn,
                                    KapasiteBoy = kapasiteBoy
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
            ExcelPackage.License.SetNonCommercialOrganization("KOU");

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
                saveDialog.FileName = "Sinav_Programi.xlsx";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                using (ExcelPackage package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("Sınav Programı");

                    // === BAŞLIK === (kolon sayısına göre merge genişletildi)
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ SINAV PROGRAMI";
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                    ws.Row(1).Height = 30;

                    // === SÜTUN BAŞLIKLARI === (Sınav Türü eklendi)
                    string[] headers = { "Tarih", "Sınav Saati", "Sınav Türü", "Ders Adı", "Öğretim Elemanı", "Derslik" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cells[2, i + 1].Value = headers[i];
                        ws.Cells[2, i + 1].Style.Font.Bold = true;
                        ws.Cells[2, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[2, i + 1].Style.Fill.BackgroundColor.SetColor(Color.Orange);
                        ws.Cells[2, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[2, i + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        ws.Cells[2, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.Black);
                    }

                    // === VERİLERİ TARİHE GÖRE GRUPLA ===
                    var satirlar = new List<ExcelSatir>();

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        var row = dataGridView1.Rows[i];
                        var info = row.Tag as RowInfo;

                        if (info?.Ders != null && info.Ders.SinavZamani.HasValue)
                        {
                            satirlar.Add(new ExcelSatir
                            {
                                Tarih = info.Baslangic.Date,
                                Saat = info.Baslangic.ToString("HH.mm"),
                                SinavTur = row.Cells[1].Value?.ToString() ?? "",
                                DersAdi = row.Cells[0].Value?.ToString() ?? "",
                                OgretimElemani = info.Ders.OgretimElemani ?? "",
                                Derslik = row.Cells[5].Value?.ToString() ?? ""
                            });
                        }
                    }

                    // Tarihe ve saate göre sırala
                    satirlar = satirlar
                        .OrderBy(s => s.Tarih)
                        .ThenBy(s => s.Saat)
                        .ToList();

                    // === TARİH GRUPLARINI OLUŞTUR ===
                    var tarihGruplari = satirlar.GroupBy(s => s.Tarih).ToList();
                    int currentRow = 3;

                    foreach (var grup in tarihGruplari)
                    {
                        int grupBaslangic = currentRow;
                        string tarihText = grup.Key.ToString("dd.MM.yyyy");

                        foreach (var satir in grup)
                        {
                            // Tarih sütunu (merge için şimdilik boş)
                            ws.Cells[currentRow, 1].Value = "";

                            // Sınav Saati
                            ws.Cells[currentRow, 2].Value = satir.Saat;
                            ws.Cells[currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // Sınav Türü
                            ws.Cells[currentRow, 3].Value = satir.SinavTur;
                            ws.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // Ders Adı
                            ws.Cells[currentRow, 4].Value = satir.DersAdi;

                            // Öğretim Elemanı
                            ws.Cells[currentRow, 5].Value = satir.OgretimElemani;

                            // Derslik - Parantez içindeki bilgileri temizle
                            string derslikTemiz = TemizleDerslikBilgisi(satir.Derslik);
                            ws.Cells[currentRow, 6].Value = derslikTemiz;

                            // Tüm hücrelere kenarlık
                            for (int col = 1; col <= 6; col++)
                            {
                                ws.Cells[currentRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.Black);
                                ws.Cells[currentRow, col].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            }

                            currentRow++;
                        }

                        // Tarih hücrelerini birleştir ve ortala
                        if (grup.Count() > 1)
                        {
                            ws.Cells[grupBaslangic, 1, currentRow - 1, 1].Merge = true;
                        }

                        ws.Cells[grupBaslangic, 1].Value = tarihText;
                        ws.Cells[grupBaslangic, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[grupBaslangic, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        ws.Cells[grupBaslangic, 1].Style.Font.Bold = true;
                        ws.Cells[grupBaslangic, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[grupBaslangic, 1].Style.Fill.BackgroundColor.SetColor(Color.LightYellow);
                    }

                    // === SÜTUN GENİŞLİKLERİ ===
                    ws.Column(1).Width = 12;  // Tarih
                    ws.Column(2).Width = 12;  // Sınav Saati
                    ws.Column(3).Width = 14;  // Sınav Türü
                    ws.Column(4).Width = 40;  // Ders Adı
                    ws.Column(5).Width = 30;  // Öğretim Elemanı
                    ws.Column(6).Width = 25;  // Derslik

                    // Tüm tabloya dış kenarlık
                    ws.Cells[2, 1, currentRow - 1, 6]
                        .Style.Border.BorderAround(ExcelBorderStyle.Medium, Color.Black);

                    // Dosyayı kaydet
                    FileInfo fi = new FileInfo(saveDialog.FileName);
                    package.SaveAs(fi);

                    MessageBox.Show("Excel dosyası başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Yardımcı sınıf
        private class ExcelSatir
        {
            public DateTime Tarih { get; set; }
            public string Saat { get; set; }
            public string SinavTur { get; set; } // Yeni alan
            public string DersAdi { get; set; }
            public string OgretimElemani { get; set; }
            public string Derslik { get; set; }
        }

        // Derslik bilgisinden parantez içindeki detayları temizle ve derslik adına çevir
        private string TemizleDerslikBilgisi(string derslikBilgisi)
        {
            if (string.IsNullOrWhiteSpace(derslikBilgisi) || derslikBilgisi == "-")
                return derslikBilgisi;

            // "Derslik Adı (42/42), Derslik Adı2 (16/42)" -> "Derslik Adı-Derslik Adı2"
            var derslikler = derslikBilgisi
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(d => d.Trim())
                .Select(d => {
                    int parantezIndex = d.IndexOf('(');
                    return parantezIndex > 0 ? d.Substring(0, parantezIndex).Trim() : d;
                })
                .Where(d => !string.IsNullOrWhiteSpace(d))
                .ToList();

            return string.Join("-", derslikler);
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void ProgramGoruntuleme_Resize(object sender, EventArgs e)
        {
            // DataGridView'i form boyutuna göre ayarla
            dataGridView1.Size = new Size(this.ClientSize.Width - 24, this.ClientSize.Height - 100);

            // Excel İndir butonunu alt kısımda ortala
            button1.Location = new Point(20, this.ClientSize.Height - 80);
        }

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