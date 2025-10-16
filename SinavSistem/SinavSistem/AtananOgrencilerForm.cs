using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;

namespace SinavSistem
{
	public class AtananOgrencilerForm : Form
	{
		private readonly Ders _ders;
		private readonly Dictionary<string, List<string>> _perRoomStudentNumbers; // derslikKodu -> ogrNo listesi
		private readonly List<Ogrenci> _tumOgrenciler;
		private readonly Dictionary<string, Derslik> _derslikHarita; // derslikKodu -> Derslik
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

			Text = $"{_ders.Kod} - {_ders.Ad} | Atanan Öğrenciler";
			StartPosition = FormStartPosition.CenterParent;
			Size = new Size(700, 500);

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
				Text = "Excel indir",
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

				var page = new TabPage($"{derslikKodu} ({ogrenciNolari.Count})");

				// Oturma düzeni paneli
				var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
				page.Controls.Add(panel);

				// Derslik boyutlarını al (öncelik: KapasiteEn/KapasiteBoy)
				int kolon = 0;
				int satir = 0;
				if (_derslikHarita.TryGetValue(derslikKodu, out var derslik))
				{
					kolon = Math.Max(0, derslik.KapasiteEn);
					satir = Math.Max(0, derslik.KapasiteBoy);
				}

				// Eğer En/Boy verisi gelmemişse (0), Kapasite'ye göre en yakın ızgara tahmini yap
				if (kolon <= 0 || satir <= 0)
				{
					int kapasite = (_derslikHarita.TryGetValue(derslikKodu, out var d2) ? Math.Max(0, d2.Kapasite) : 0);
					if (kapasite > 0)
					{
						int c = (int)Math.Ceiling(Math.Sqrt(kapasite));
						int r = (int)Math.Ceiling((double)kapasite / c);
						kolon = (kolon <= 0 ? c : kolon);
						satir = (satir <= 0 ? r : satir);
					}
					else
					{
						// Son çare, küçük bir ızgara
						kolon = (kolon <= 0 ? 5 : kolon);
						satir = (satir <= 0 ? 10 : satir);
					}
				}

				int toplamKoltuk = Math.Max(1, kolon * satir);
				var ogrNoList = ogrenciNolari.ToList();
				// Kopyayı azaltmak için karıştır: satır/sütunda ardışık numaralar olmasın diye
				ShuffleDeterministic(ogrNoList, derslikKodu);

				// Her koltukta kaç öğrenci olmalı?
				// Dersliğin toplam kapasitesi sıra sayısından büyükse 2'li oturma (sağ/sol), aksi halde tekli
				int derslikToplamKapasite = (derslik != null ? Math.Max(0, derslik.Kapasite) : 0);
				int perSeatSlots = (derslikToplamKapasite > toplamKoltuk) ? 2 : 1;
				perSeatSlots = Math.Min(2, Math.Max(1, perSeatSlots));

				// Parite öncelikli dağıtım: tek satırda tek sütun, çift satırda çift sütun önce
				var seatOrder = new List<(int r, int c)>(toplamKoltuk);
				// 1. geçiş: (r%2)==(c%2)
				for (int r = 0; r < satir; r++)
				{
					for (int c = 0; c < kolon; c++)
					{
						if ((r % 2) == (c % 2)) seatOrder.Add((r, c));
					}
				}
				// 2. geçiş: kalan koltuklar
				for (int r = 0; r < satir; r++)
				{
					for (int c = 0; c < kolon; c++)
					{
						if (!seatOrder.Contains((r, c))) seatOrder.Add((r, c));
					}
				}

				var leftAssign = new Dictionary<(int r, int c), string>();
				var rightAssign = new Dictionary<(int r, int c), string>();

				int idx = 0;
				foreach (var seat in seatOrder)
				{
					if (idx >= ogrNoList.Count) break;
					leftAssign[seat] = ogrNoList[idx++];
				}
				if (perSeatSlots > 1 && idx < ogrNoList.Count)
				{
					foreach (var seat in seatOrder)
					{
						if (idx >= ogrNoList.Count) break;
						rightAssign[seat] = ogrNoList[idx++];
					}
				}

				// Görsel ölçüler (biraz daha büyüt)
				int seatWidth = 200;
				int seatHeight = 125;
				int padding = 16;
				int innerPadding = 8;

				for (int r = 0; r < satir; r++)
				{
					for (int c = 0; c < kolon; c++)
					{
						int thisSeatCount = perSeatSlots;

						var seat = new Panel
						{
							BorderStyle = BorderStyle.FixedSingle,
							BackColor = Color.FromArgb(248, 250, 252),
							Width = seatWidth,
							Height = seatHeight,
							Left = padding + c * (seatWidth + padding),
							Top = padding + r * (seatHeight + padding)
						};

						// Koltuk başlığı (sıra-sütun)
						var header = new Label
						{
							Text = $"{r + 1}-{c + 1}",
							AutoSize = false,
							Font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Bold),
							Dock = DockStyle.Top,
							Height = 16,
							TextAlign = ContentAlignment.MiddleCenter
						};
						seat.Controls.Add(header);

						// Öğrenci bölmeleri
						if (thisSeatCount <= 1)
						{
							if (leftAssign.TryGetValue((r, c), out var ogrNo))
							{
								var label = CreateStudentLabel(ogrNo);
								label.Dock = DockStyle.Fill;
								seat.Controls.Add(label);
							}
						}
						else
						{
							var leftPanel = new Panel { Dock = DockStyle.Left, Width = (seatWidth - innerPadding) / 2 };
							var rightPanel = new Panel { Dock = DockStyle.Fill };
							seat.Controls.Add(rightPanel);
							seat.Controls.Add(leftPanel);

							if (leftAssign.TryGetValue((r, c), out var ogrNoL))
							{
								var label = CreateStudentLabel(ogrNoL);
								label.Dock = DockStyle.Fill;
								leftPanel.Controls.Add(label);
							}
							if (rightAssign.TryGetValue((r, c), out var ogrNoR))
							{
								var label = CreateStudentLabel(ogrNoR);
								label.Dock = DockStyle.Fill;
								rightPanel.Controls.Add(label);
							}
						}

						panel.Controls.Add(seat);
					}
				}

				_tab.TabPages.Add(page);
			}
		}

		private void ExportButton_Click(object sender, EventArgs e)
		{
			try
			{
				using (var fbd = new FolderBrowserDialog { Description = "Excel çıktılarının kaydedileceği klasörü seçin" })
				{
					if (fbd.ShowDialog(this) != DialogResult.OK) return;

					ExcelPackage.License.SetNonCommercialOrganization("KOU");

					foreach (var kv in _perRoomStudentNumbers)
					{
						string derslikKodu = kv.Key;
						string safeDerslik = SanitizeFileName(derslikKodu);
						string safeDers = SanitizeFileName(_ders.Kod ?? "DERS");
						var ogrNoListOriginal = (kv.Value ?? new List<string>()).ToList();

						int kolon = 0, satir = 0, kapasite = 0;
						if (_derslikHarita.TryGetValue(derslikKodu, out var derslik))
						{
							kolon = Math.Max(0, derslik.KapasiteEn);
							satir = Math.Max(0, derslik.KapasiteBoy);
							kapasite = Math.Max(0, derslik.Kapasite);
						}
						if (kolon <= 0 || satir <= 0)
						{
							if (kapasite > 0)
							{
								int c = (int)Math.Ceiling(Math.Sqrt(kapasite));
								int r = (int)Math.Ceiling((double)kapasite / c);
								kolon = (kolon <= 0 ? c : kolon);
								satir = (satir <= 0 ? r : satir);
							}
							else { kolon = (kolon <= 0 ? 5 : kolon); satir = (satir <= 0 ? 10 : satir); }
						}

						int toplamKoltuk = Math.Max(1, kolon * satir);
						var ogrNoList = ogrNoListOriginal.ToList();
						ShuffleDeterministic(ogrNoList, derslikKodu);
						int perSeatSlots = (kapasite > toplamKoltuk) ? 2 : 1;
						perSeatSlots = Math.Min(2, Math.Max(1, perSeatSlots));

						// Parite öncelikli seat order
						var seatOrder = new List<(int r, int c)>(toplamKoltuk);
						for (int r = 0; r < satir; r++)
							for (int c = 0; c < kolon; c++)
								if ((r % 2) == (c % 2)) seatOrder.Add((r, c));
						for (int r = 0; r < satir; r++)
							for (int c = 0; c < kolon; c++)
								if (!seatOrder.Contains((r, c))) seatOrder.Add((r, c));

						var leftAssign = new Dictionary<(int r, int c), string>();
						var rightAssign = new Dictionary<(int r, int c), string>();
						int idx = 0;
						foreach (var seat in seatOrder)
						{
							if (idx >= ogrNoList.Count) break;
							leftAssign[seat] = ogrNoList[idx++];
						}
						if (perSeatSlots > 1 && idx < ogrNoList.Count)
						{
							foreach (var seat in seatOrder)
							{
								if (idx >= ogrNoList.Count) break;
								rightAssign[seat] = ogrNoList[idx++];
							}
						}

						using (var package = new ExcelPackage())
						{
							string sheetName = TruncateForWorksheetName(safeDerslik);
							if (string.IsNullOrWhiteSpace(sheetName)) sheetName = "Derslik";
							var ws = package.Workbook.Worksheets.Add(sheetName);
							// Üst bilgi: Ders Kodu ve Derslik Kodu
							ws.Cells[1, 1].Value = "Ders Kodu";
							ws.Cells[1, 2].Value = _ders.Kod ?? string.Empty;
							ws.Cells[2, 1].Value = "Derslik Kodu";
							ws.Cells[2, 2].Value = derslikKodu;
							ws.Cells[1, 1, 2, 1].Style.Font.Bold = true;

							// Görsel ızgara: her koltuk 1 (tekli) ya da 2 (çiftli) hücre genişliğinde, arada 1 boşluk sütunu
							int seatCols = (perSeatSlots > 1 ? 2 : 1);
							int spacer = 1;
							int totalCols = kolon * (seatCols + spacer);
							int startRow = 4; // 1-2: başlıklar, 3: boş satır, 4..: ızgara

							// Sütun genişlikleri
							for (int col = 1; col <= totalCols; col++)
							{
								bool isSpacer = (col % (seatCols + spacer)) == 0;
								ws.Column(col).Width = isSpacer ? 2 : (seatCols == 2 ? 18 : 22);
							}

							// Satır yükseklikleri
							for (int r = 0; r < satir; r++) ws.Row(startRow + r).Height = (seatCols == 2 ? 28 : 30);

							// Hücre doldurma yardımcıları
							void StyleSeat(int r1, int c1, int r2, int c2)
							{
								var range = ws.Cells[r1, c1, r2, c2];
								range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
								range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
								range.Style.WrapText = true;
								range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
								range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
								range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
								range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
							}

							int GetColStart(int seatC)
							{
								return 1 + seatC * (seatCols + spacer);
							}

							for (int r = 0; r < satir; r++)
							{
								for (int c = 0; c < kolon; c++)
								{
									int colStart = GetColStart(c);
									if (perSeatSlots == 1)
									{
										string text = "";
										if (leftAssign.TryGetValue((r, c), out var no))
										{
											var o = _tumOgrenciler.FirstOrDefault(x => string.Equals(x.OgrenciNo, no, StringComparison.OrdinalIgnoreCase));
											text = string.IsNullOrWhiteSpace(o?.AdSoyad) ? no : ($"{o.AdSoyad}\n{no}");
										}
										ws.Cells[startRow + r, colStart].Value = text;
										StyleSeat(startRow + r, colStart, startRow + r, colStart);
									}
									else
									{
										// Sol
										string leftText = "";
										if (leftAssign.TryGetValue((r, c), out var noL))
										{
											var o = _tumOgrenciler.FirstOrDefault(x => string.Equals(x.OgrenciNo, noL, StringComparison.OrdinalIgnoreCase));
											leftText = string.IsNullOrWhiteSpace(o?.AdSoyad) ? noL : ($"{o.AdSoyad}\n{noL}");
										}
										ws.Cells[startRow + r, colStart].Value = leftText;
										StyleSeat(startRow + r, colStart, startRow + r, colStart);

										// Sağ
										string rightText = "";
										if (rightAssign.TryGetValue((r, c), out var noR))
										{
											var o = _tumOgrenciler.FirstOrDefault(x => string.Equals(x.OgrenciNo, noR, StringComparison.OrdinalIgnoreCase));
											rightText = string.IsNullOrWhiteSpace(o?.AdSoyad) ? noR : ($"{o.AdSoyad}\n{noR}");
										}
										ws.Cells[startRow + r, colStart + 1].Value = rightText;
										StyleSeat(startRow + r, colStart + 1, startRow + r, colStart + 1);
									}
								}
								string fileName = $"{safeDers}_{safeDerslik}_OturmaDuzeni.xlsx";
								string fullPath = System.IO.Path.Combine(fbd.SelectedPath, fileName);
								package.SaveAs(new System.IO.FileInfo(fullPath));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, $"Excel dışa aktarım hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private static string SanitizeFileName(string name)
		{
			if (string.IsNullOrWhiteSpace(name)) return "";
			var invalid = System.IO.Path.GetInvalidFileNameChars();
			var safe = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
			return safe.Trim();
		}

		private static string TruncateForWorksheetName(string name)
		{
			if (string.IsNullOrEmpty(name)) return name;
			// Excel sheet name max 31 chars and cannot contain: : \\/ ? * [ ]
			string cleaned = name;
			char[] forbidden = new[] { ':', '\\', '/', '?', '*', '[', ']' };
			cleaned = new string(cleaned.Select(ch => forbidden.Contains(ch) ? '-' : ch).ToArray());
			if (cleaned.Length > 31) cleaned = cleaned.Substring(0, 31);
			return cleaned;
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
	}
}


