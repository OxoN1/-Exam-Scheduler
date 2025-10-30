using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace SinavSistem
{
    public class AtananOgrencilerForm : Form
    {
        private readonly Ders _ders;
        private readonly Dictionary<string, List<string>> _perRoomStudentNumbers; // derslikKodu -> ogrNo listesi
        private readonly List<Ogrenci> _tumOgrenciler;
        private readonly Dictionary<string, Derslik> _derslikHarita; // derslikKodu -> Derslik
        private readonly Dictionary<string, int> _derslikSiraYapisi; // derslikKodu -> sira_yapisi (bir sırada kaç kişi)
        private readonly string _connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        private TabControl _tab;

        public AtananOgrencilerForm(
            Ders ders,
            Dictionary<string, List<string>> perRoomStudentNumbers,
            List<Ogrenci> tumOgrenciler,
            Dictionary<string, Derslik> derslikHarita)
        {
            _ders = ders;
            _perRoomStudentNumbers = perRoomStudentNumbers ?? new Dictionary<string, List<string>>();
            _tumOgrenciler = tumOgrenciler ?? new List<Ogrenci>();
            _derslikHarita = derslikHarita ?? new Dictionary<string, Derslik>(StringComparer.OrdinalIgnoreCase);
            _derslikSiraYapisi = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            Text = $"{_ders.Kod} - {_ders.Ad} | Atanan Öğrenciler";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 800);

            InitializeUI();
        }

        private void InitializeUI()
        {
            _tab = new TabControl
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(_tab);

            var exportButton = new Button
            {
                Text = "PDF indir",
                Dock = DockStyle.Bottom,
                Height = 36
            };
            exportButton.Click += ExportButton_Click;
            Controls.Add(exportButton);

            if (_perRoomStudentNumbers.Count == 0)
            {
                var page = new TabPage("Derslik Yok")
                {
                    ToolTipText = "Atanmış derslik bulunamadı"
                };
                var emptyLabel = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = "Bu ders için atanmış derslik veya öğrenci bulunamadı."
                };
                page.Controls.Add(emptyLabel);
                _tab.TabPages.Add(page);
                return;
            }

            // Her derslik için bir sekme oluştur
            foreach (var kv in _perRoomStudentNumbers.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
            {
                var derslikKodu = kv.Key;
                var ogrenciNolari = kv.Value ?? new List<string>();

                // Eğer haritada yoksa veritabanından dene
                TryEnsureDerslikFromDb(derslikKodu);

                var page = new TabPage($"{derslikKodu} ({ogrenciNolari.Count})");

                // Oturma düzeni paneli
                var container = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
                page.Controls.Add(container);

                // Derslik boyutlarını al (öncelik: KapasiteEn/KapasiteBoy)
                int enineSira = 0; // kaç "bench" yatayda
                int boyunaSira = 0; // kaç sıra (ön-arka)
                int siraYapisi = 1; // bir sırada kaç kişi (bench başına koltuk sayısı)
                int kapasite = 0;

                if (_derslikHarita.TryGetValue(derslikKodu, out var derslik))
                {
                    enineSira = Math.Max(0, derslik.KapasiteEn);
                    boyunaSira = Math.Max(0, derslik.KapasiteBoy);
                    kapasite = Math.Max(0, derslik.Kapasite);
                }
                if (_derslikSiraYapisi.TryGetValue(derslikKodu, out var sy))
                    siraYapisi = Math.Max(1, sy);

                // Eğer enine/boyuna verilmemişse kapasite ve sira_yapisi'na göre tahmin yap
                int benchesCount = Math.Max(1, enineSira);
                int rowsCount = Math.Max(1, boyunaSira);
                if (enineSira <= 0 || boyunaSira <= 0)
                {
                    if (kapasite > 0)
                    {
                        int benchesPerRow = (int)Math.Ceiling(Math.Sqrt((double)kapasite / Math.Max(1, siraYapisi)));
                        benchesCount = Math.Max(1, benchesPerRow);
                        int totalCols = benchesCount * Math.Max(1, siraYapisi);
                        rowsCount = (int)Math.Ceiling((double)kapasite / totalCols);
                    }
                    else
                    {
                        benchesCount = Math.Max(3, enineSira == 0 ? 3 : enineSira);
                        rowsCount = Math.Max(5, boyunaSira == 0 ? 5 : boyunaSira);
                    }
                }

                int seatsPerBench = Math.Max(1, siraYapisi);
                int totalColsLogical = benchesCount * seatsPerBench;
                int toplamKoltuk = Math.Max(1, totalColsLogical * rowsCount);

                var ogrNoList = ogrenciNolari.ToList();
                ShuffleDeterministic(ogrNoList, derslikKodu);

                // Tüm dolu olacak pozisyonların listesi (row, bench, pos)
                var targetPositions = new List<(int row, int bench, int pos)>();
                var benchPositionsCache = new Dictionary<int, List<int>>();
                for (int b = 0; b < benchesCount; b++)
                {
                    benchPositionsCache[b] = GetPositionsForBench(seatsPerBench);
                }
                for (int r = 0; r < rowsCount; r++)
                {
                    for (int b = 0; b < benchesCount; b++)
                    {
                        foreach (var p in benchPositionsCache[b])
                            targetPositions.Add((r, b, p));
                    }
                }

                // Öğrencileri targetPositions sırasına göre ata (deterministik karışık liste kullanılıyor)
                var assign = new Dictionary<(int row, int bench, int pos), string>();
                int index = 0;
                foreach (var pos in targetPositions)
                {
                    if (index >= ogrNoList.Count) break;
                    assign[pos] = ogrNoList[index++];
                }

                // Görsel: büyük masa paneli (ekranda gösterme)
                int seatSize = 140;
                int seatGap = 20;
                int benchGapExtra = 60;

                int totalVisualCols = benchesCount * seatsPerBench + (benchesCount - 1);
                int visualWidth = totalVisualCols * seatSize + (totalVisualCols + 1) * seatGap + (benchesCount - 1) * (benchGapExtra - seatGap);
                int visualHeight = rowsCount * seatSize + (rowsCount + 1) * seatGap;

                var tablePanel = new Panel
                {
                    Width = Math.Max(visualWidth, 1100),
                    Height = Math.Max(visualHeight, 700),
                    Left = 20,
                    Top = 20,
                    BackColor = Color.FromArgb(235, 236, 240),
                    BorderStyle = BorderStyle.FixedSingle,
                    AutoScroll = false
                };

                tablePanel.Left = Math.Max(20, (container.ClientSize.Width - tablePanel.Width) / 2);
                container.Controls.Add(tablePanel);

                for (int r = 0; r < rowsCount; r++)
                {
                    for (int b = 0; b < benchesCount; b++)
                    {
                        int benchVisualColStart = b * (seatsPerBench + 1);
                        for (int p = 0; p < seatsPerBench; p++)
                        {
                            int visualColIndex = benchVisualColStart + p;
                            int x = seatGap + visualColIndex * (seatSize + seatGap) + b * (benchGapExtra - seatGap);
                            int y = seatGap + r * (seatSize + seatGap);

                            var seatBox = new Panel
                            {
                                Width = seatSize,
                                Height = seatSize,
                                Left = x,
                                Top = y,
                                BackColor = Color.White,
                                BorderStyle = BorderStyle.FixedSingle,
                            };

                            var head = new Label
                            {
                                AutoSize = false,
                                Height = 24,
                                Dock = DockStyle.Top,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold),
                                Text = $"{r + 1}-{b + 1}.{p + 1}"
                            };
                            seatBox.Controls.Add(head);

                            if (assign.TryGetValue((r, b, p), out var ogrNo))
                            {
                                var lbl = new Label
                                {
                                    AutoSize = false,
                                    Dock = DockStyle.Fill,
                                    TextAlign = ContentAlignment.MiddleCenter,
                                    Font = new Font(FontFamily.GenericSansSerif, 12),
                                    Text = _tumOgrenciler.FirstOrDefault(o => string.Equals(o.OgrenciNo, ogrNo, StringComparison.OrdinalIgnoreCase)) is var o && o != null ? $"{o.AdSoyad}\n{ogrNo}" : ogrNo
                                };
                                seatBox.Controls.Add(lbl);
                            }
                            else
                            {
                                var lbl = new Label
                                {
                                    AutoSize = false,
                                    Dock = DockStyle.Fill,
                                    TextAlign = ContentAlignment.MiddleCenter,
                                    Text = "",
                                    ForeColor = Color.Gray
                                };
                                seatBox.Controls.Add(lbl);
                            }

                            tablePanel.Controls.Add(seatBox);
                        }
                    }
                }

                // NOT: artık masa başlığı altında açıklama yok (kullanıcı isteği)
                _tab.TabPages.Add(page);
            }
        }

        // Veritabanından derslik bilgisini çek ve haritaya / siraYapisi sözlüküne ekle
        private void TryEnsureDerslikFromDb(string derslikKodu)
        {
            if (string.IsNullOrWhiteSpace(derslikKodu)) return;
            if (_derslikHarita.ContainsKey(derslikKodu) && _derslikSiraYapisi.ContainsKey(derslikKodu)) return;

            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"SELECT derslik_kodu, derslik_adi, derslik_kapasitesi, enine_sira, boyuna_sira, sira_yapisi
									 FROM derslik
									 WHERE derslik_kodu = @kod
									 LIMIT 1";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kod", derslikKodu);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var kod = reader["derslik_kodu"]?.ToString();
                                var ad = reader["derslik_adi"]?.ToString();
                                int kapasite = reader["derslik_kapasitesi"] == DBNull.Value ? 0 : Convert.ToInt32(reader["derslik_kapasitesi"]);
                                int enine = reader["enine_sira"] == DBNull.Value ? 0 : Convert.ToInt32(reader["enine_sira"]);
                                int boyuna = reader["boyuna_sira"] == DBNull.Value ? 0 : Convert.ToInt32(reader["boyuna_sira"]);
                                int siraYapisi = reader["sira_yapisi"] == DBNull.Value ? 1 : Convert.ToInt32(reader["sira_yapisi"]);

                                var derslik = new Derslik
                                {
                                    DerslikKodu = kod ?? derslikKodu,
                                    DerslikAdi = ad ?? string.Empty,
                                    Kapasite = kapasite,
                                    KapasiteEn = enine,
                                    KapasiteBoy = boyuna
                                };
                                _derslikHarita[derslikKodu] = derslik;
                                _derslikSiraYapisi[derslikKodu] = Math.Max(1, siraYapisi);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Derslik DB okunamadı ({derslikKodu}): {ex.Message}");
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (var fbd = new FolderBrowserDialog { Description = "PDF çıktılarının kaydedileceği klasörü seçin" })
                {
                    if (fbd.ShowDialog(this) != DialogResult.OK) return;

                    foreach (var kv in _perRoomStudentNumbers)
                    {
                        string derslikKodu = kv.Key;
                        string safeDerslik = SanitizeFileName(derslikKodu);
                        string safeDers = SanitizeFileName(_ders.Kod ?? "DERS");
                        var ogrNoListOriginal = (kv.Value ?? new List<string>()).ToList();

                        // DB'den info al (gerekirse)
                        TryEnsureDerslikFromDb(derslikKodu);

                        int enineSira = 0, boyunaSira = 0, kapasite = 0, siraYapisi = 1;
                        if (_derslikHarita.TryGetValue(derslikKodu, out var derslik))
                        {
                            enineSira = Math.Max(0, derslik.KapasiteEn);
                            boyunaSira = Math.Max(0, derslik.KapasiteBoy);
                            kapasite = Math.Max(0, derslik.Kapasite);
                        }
                        if (_derslikSiraYapisi.TryGetValue(derslikKodu, out var sy)) siraYapisi = Math.Max(1, sy);

                        int benchesCount = Math.Max(1, enineSira);
                        int rowsCount = Math.Max(1, boyunaSira);
                        if (enineSira <= 0 || boyunaSira <= 0)
                        {
                            if (kapasite > 0)
                            {
                                int benchesPerRow = (int)Math.Ceiling(Math.Sqrt((double)kapasite / Math.Max(1, siraYapisi)));
                                benchesCount = Math.Max(1, benchesPerRow);
                                int totalCols = benchesCount * Math.Max(1, siraYapisi);
                                rowsCount = (int)Math.Ceiling((double)kapasite / totalCols);
                            }
                            else
                            {
                                benchesCount = Math.Max(3, siraYapisi * 2);
                                rowsCount = 10;
                            }
                        }

                        int seatsPerBench = Math.Max(1, siraYapisi);
                        int totalColsLogical = benchesCount * seatsPerBench;
                        int toplamKoltuk = Math.Max(1, totalColsLogical * rowsCount);

                        var ogrNoList = ogrNoListOriginal.ToList();
                        ShuffleDeterministic(ogrNoList, derslikKodu);

                        // benchPositionsCache oluştur
                        Dictionary<int, List<int>> benchPositionsCache = new Dictionary<int, List<int>>();
                        for (int b = 0; b < benchesCount; b++)
                        {
                            benchPositionsCache[b] = GetPositionsForBench(seatsPerBench);
                        }

                        // hedef pozisyon listesi oluştur ve ata
                        var targetPositions = new List<(int row, int bench, int pos)>();
                        for (int r = 0; r < rowsCount; r++)
                            for (int b = 0; b < benchesCount; b++)
                                foreach (var p in benchPositionsCache[b])
                                    targetPositions.Add((r, b, p));

                        var assign = new Dictionary<(int row, int bench, int pos), string>();
                        int idx = 0;
                        foreach (var pos in targetPositions)
                        {
                            if (idx >= ogrNoList.Count) break;
                            assign[pos] = ogrNoList[idx++];
                        }

                        // PDF oluştur
                        using (var doc = new PdfDocument())
                        {
                            // Sabitler
                            const double margin = 40;
                            double pdfBenchGapExtra = 20;
                            double pdfSeatGap = 8;
                            const double minBoxSize = 22; // okunabilir minimum; gerekirse arttırılabilir

                            // İlk sayfadan önce sayfa boyutunu al (A4 landscape kullanılıyor)
                            // Sayfa yaratıp ölçü alacağız ama asıl içeriği sayfa başına bölerek ekleyeceğiz.
                            // Bunun için döngü içerisinde yeni sayfa oluşturacağız.

                            // Bu helper kombinasyon aramasını yapar: benchesPerPage ve rowsPerPage belirlenir
                            int chosenBenchesPerPage = 1;
                            int chosenRowsPerPage = 1;
                            double chosenBoxSize = minBoxSize;

                            // Deneme yapabilmek için bir "örnek sayfa" oluşturup ölçü alıyoruz
                            var tmpPage = doc.AddPage();
                            tmpPage.Orientation = PdfSharp.PageOrientation.Landscape;
                            double availW = tmpPage.Width.Point - 2 * margin;
                            double availH = tmpPage.Height.Point - 2 * margin;
                            doc.Pages.RemoveAt(0); // geçici sayfayı kaldır

                            bool found = false;
                            // Öncelik: daha fazla bench ve daha fazla row içeren kombinasyonları tercih et
                            for (int bpp = benchesCount; bpp >= 1 && !found; bpp--)
                            {
                                for (int rpp = rowsCount; rpp >= 1; rpp--)
                                {
                                    int colsCountPage = bpp * seatsPerBench;
                                    double totalBenchGapsPage = Math.Max(0, (bpp - 1)) * pdfBenchGapExtra;
                                    double totalSeatGapsPage = (colsCountPage + 1) * pdfSeatGap;
                                    double boxW = (availW - totalBenchGapsPage - totalSeatGapsPage) / Math.Max(1, colsCountPage);

                                    double totalRowSeatGaps = (rpp + 1) * pdfSeatGap;
                                    double boxH = (availH - totalRowSeatGaps) / Math.Max(1, rpp);

                                    double boxSize = Math.Min(boxW, boxH);

                                    if (boxSize >= minBoxSize)
                                    {
                                        chosenBenchesPerPage = bpp;
                                        chosenRowsPerPage = rpp;
                                        chosenBoxSize = boxSize;
                                        found = true;
                                        break;
                                    }
                                }
                            }

                            // Eğer hiçbir kombinasyon minBoxSize'a ulaşmadıysa en uygun (en büyük) kombinasyonu seçelim:
                            if (!found)
                            {
                                double bestScore = -1;
                                for (int bpp = benchesCount; bpp >= 1; bpp--)
                                {
                                    for (int rpp = rowsCount; rpp >= 1; rpp--)
                                    {
                                        int colsCountPage = bpp * seatsPerBench;
                                        double totalBenchGapsPage = Math.Max(0, (bpp - 1)) * pdfBenchGapExtra;
                                        double totalSeatGapsPage = (colsCountPage + 1) * pdfSeatGap;
                                        double boxW = (availW - totalBenchGapsPage - totalSeatGapsPage) / Math.Max(1, colsCountPage);

                                        double totalRowSeatGaps = (rpp + 1) * pdfSeatGap;
                                        double boxH = (availH - totalRowSeatGaps) / Math.Max(1, rpp);

                                        double boxSize = Math.Min(boxW, boxH);
                                        // score: daha büyük boxSize ve daha az sayfa tercih edilsin
                                        double hPages = Math.Ceiling((double)benchesCount / bpp);
                                        double vPages = Math.Ceiling((double)rowsCount / rpp);
                                        double pages = hPages * vPages;
                                        double score = boxSize - pages * 0.5;
                                        if (score > bestScore)
                                        {
                                            bestScore = score;
                                            chosenBenchesPerPage = bpp;
                                            chosenRowsPerPage = rpp;
                                            chosenBoxSize = boxSize;
                                        }
                                    }
                                }
                            }

                            // Hesaplanan değerlerle kaç sayfa olacağını belirle
                            int horizPages = (int)Math.Ceiling((double)benchesCount / chosenBenchesPerPage);
                            int vertPages = (int)Math.Ceiling((double)rowsCount / chosenRowsPerPage);
                            int totalPages = horizPages * vertPages;

                            // Fontlar için küçük ayar (boxSize'a bağlı)
                            // sayfa döngüsü
                            int globalPageIndex = 0;
                            for (int py = 0; py < vertPages; py++)
                            {
                                for (int px = 0; px < horizPages; px++)
                                {
                                    globalPageIndex++;
                                    var page = doc.AddPage();
                                    page.Orientation = PdfSharp.PageOrientation.Landscape;
                                    var gfx = XGraphics.FromPdfPage(page);

                                    double availW2 = page.Width.Point - 2 * margin;
                                    double availH2 = page.Height.Point - 2 * margin;

                                    // bu sayfada hangi bench ve row'lar var
                                    int startBench = px * chosenBenchesPerPage;
                                    int endBenchExcluded = Math.Min(benchesCount, startBench + chosenBenchesPerPage);
                                    int startRow = py * chosenRowsPerPage;
                                    int endRowExcluded = Math.Min(rowsCount, startRow + chosenRowsPerPage);

                                    int colsCountPage = (endBenchExcluded - startBench) * seatsPerBench;
                                    double totalBenchGapsPage = Math.Max(0, (endBenchExcluded - startBench - 1)) * pdfBenchGapExtra;
                                    double totalSeatGapsPage = (colsCountPage + 1) * pdfSeatGap;
                                    double boxW = (availW2 - totalBenchGapsPage - totalSeatGapsPage) / Math.Max(1, colsCountPage);

                                    double totalRowSeatGaps = ((endRowExcluded - startRow) + 1) * pdfSeatGap;
                                    double boxH = (availH2 - totalRowSeatGaps) / Math.Max(1, (endRowExcluded - startRow));

                                    double boxSize = Math.Max(6, Math.Min(boxW, boxH)); // küçük bir alt limit
                                                                                        // table background
                                    var tableRect = new XRect(margin, margin, availW2, availH2);
                                    gfx.DrawRectangle(XBrushes.LightGray, tableRect);

                                    // fontlar
                                    var headFont = new XFont("Arial", Math.Max(7, boxSize * 0.12), XFontStyleEx.Bold);
                                    var titleFont = new XFont("Arial", 12, XFontStyleEx.Bold);

                                    double headFontHeight = GetFontHeight(headFont, gfx);

                                    // Başlık (ders bilgisi + sayfa no)
                                    gfx.DrawString($"{_ders.Kod} - {_ders.Ad}  |  Derslik: {derslikKodu}    Sayfa: {globalPageIndex}/{totalPages}", titleFont, XBrushes.Black,
                                        new XRect(margin, 10, page.Width.Point - 2 * margin, 24), XStringFormats.TopLeft);

                                    // çizimler: sadece startRow..endRow-1 ve startBench..endBench-1
                                    for (int r = startRow; r < endRowExcluded; r++)
                                    {
                                        for (int b = startBench; b < endBenchExcluded; b++)
                                        {
                                            for (int p = 0; p < seatsPerBench; p++)
                                            {
                                                int visualColIndex = (b - startBench) * seatsPerBench + p;
                                                double x = margin + pdfSeatGap + visualColIndex * (boxSize + pdfSeatGap) + (b - startBench) * pdfBenchGapExtra;
                                                double y = margin + pdfSeatGap + (r - startRow) * (boxSize + pdfSeatGap);

                                                var seatRect = new XRect(x, y, boxSize, boxSize);
                                                gfx.DrawRectangle(XPens.Black, XBrushes.White, seatRect);

                                                // başlık küçük
                                                string headText = $"{r + 1}-{b + 1}.";
                                                gfx.DrawString(headText, headFont, XBrushes.Black,
                                                    new XRect(x + 2, y + 2, boxSize - 4, headFontHeight), XStringFormats.TopCenter);

                                                // içerik
                                                if (assign.TryGetValue((r, b, p), out var no))
                                                {
                                                    var o = _tumOgrenciler.FirstOrDefault(xk => string.Equals(xk.OgrenciNo, no, StringComparison.OrdinalIgnoreCase));
                                                    string nameLine = o != null && !string.IsNullOrWhiteSpace(o.AdSoyad) ? $"{o.AdSoyad}\n{no}" : no;

                                                    var lines = nameLine.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                                                    double textAreaTop = y + headFontHeight + 4;
                                                    double textAreaHeight = boxSize - headFontHeight - 8;
                                                    double fontSize = Math.Max(6, Math.Min(boxSize * 0.14, 12));
                                                    XFont currentFont = new XFont("Arial", fontSize, XFontStyleEx.Regular);

                                                    double lineHeight = GetFontHeight(currentFont, gfx);

                                                    while (lineHeight * lines.Length > textAreaHeight && fontSize > 4)
                                                    {
                                                        fontSize *= 0.9;
                                                        currentFont = new XFont("Arial", fontSize, XFontStyleEx.Regular);
                                                        lineHeight = GetFontHeight(currentFont, gfx);
                                                    }

                                                    double totalLinesHeight = lineHeight * lines.Length;
                                                    double startY = textAreaTop + Math.Max(0, (textAreaHeight - totalLinesHeight) / 2.0);

                                                    for (int li = 0; li < lines.Length; li++)
                                                    {
                                                        gfx.DrawString(lines[li].Trim(), currentFont, XBrushes.Black,
                                                            new XRect(x + 4, startY + li * lineHeight, boxSize - 8, lineHeight), XStringFormats.Center);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            // Dosyayı kaydet
                            string fileName = $"{safeDers}_{safeDerslik}_OturmaDuzeni.pdf";
                            string fullPath = Path.Combine(fbd.SelectedPath, fileName);
                            doc.Save(fullPath);
                        }
                    }
                }

                MessageBox.Show(this, "PDF dosyaları oluşturuldu.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"PDF dışa aktarım hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            var invalid = Path.GetInvalidFileNameChars();
            var safe = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
            return safe.Trim();
        }

        // Seed'i derslik kodundan türeterek deterministik ama karışık bir sıralama yap
        private void ShuffleDeterministic(List<string> list, string seedKey)
        {
            if (list == null || list.Count <= 1) return;
            int seed = 0;
            if (!string.IsNullOrEmpty(seedKey))
            {
                foreach (char ch in seedKey)
                {
                    seed = unchecked(seed * 31 + ch);
                }
            }
            var rand = new Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (string a, string b) = (list[i], list[j]);
                list[i] = b;
                list[j] = a;
            }
        }

        private Label CreateStudentLabel(string ogrNo)
        {
            var ogr = _tumOgrenciler.FirstOrDefault(o => string.Equals(o.OgrenciNo, ogrNo, StringComparison.OrdinalIgnoreCase));
            string adSoyad = ogr?.AdSoyad ?? "";
            var lbl = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = string.IsNullOrWhiteSpace(adSoyad) ? ogrNo : $"{adSoyad}\n{ogrNo}"
            };
            return lbl;
        }

        // Her bench için kaç koltuğun dolu olacağını belirler (örn: 2->1,3->2,4->2)
        private int DetermineOccupiedCount(int seats)
        {
            return Math.Min(seats, (int)Math.Ceiling(seats / 2.0));
        }

        // Bench içindeki dolu pozisyonları döndürür.
        // Yeni davranış: her zaman alternasyon (dolu-boş-dolu-boş...) öncelikli — 0,2,4,... ile başlar.
        private List<int> GetPositionsForBench(int seats)
        {
            var positions = new List<int>();
            int occ = DetermineOccupiedCount(seats);
            if (occ <= 0) return positions;
            if (occ >= seats)
            {
                for (int i = 0; i < seats; i++) positions.Add(i);
                return positions;
            }

            // Öncelik: çift indeksler -> 0,2,4,... (dolu-boş-dolu)
            for (int i = 0; positions.Count < occ && i < seats; i += 2)
            {
                positions.Add(i);
            }

            // Eğer hala eksik varsa tek indekslerle tamamla (nadiren gerekir)
            for (int i = 1; positions.Count < occ && i < seats; i += 2)
            {
                if (!positions.Contains(i)) positions.Add(i);
            }

            positions.Sort();
            return positions;
        }

        private void InitializeComponent()
        {

        }

        // Güvenli font yüksekliği alıcı
        private double GetFontHeight(XFont font, XGraphics gfx)
        {
            if (font == null) return 0;
            try
            {
                // Öncelikle XGraphics ile olan overload'ı dene
                return font.GetHeight(gfx);
            }
            catch
            {
                try
                {
                    // Fallback: parametresiz GetHeight
                    return font.GetHeight();
                }
                catch
                {
                    // Son çare: font.Size ile yaklaşık yükseklik (satır yüksekliği ≈ 1.2 * pointSize)
                    return Math.Max(1.0, font.Size * 1.2);
                }
            }
        }
    }
}


