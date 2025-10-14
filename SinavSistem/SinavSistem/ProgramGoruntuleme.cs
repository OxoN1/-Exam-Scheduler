using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class ProgramGoruntuleme : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ders> _dersler;
        private string _bolum;
        public string _baslangic { get; set; }
        public string _bekleme { get; set; }
        public bool _ayni { get; set; }

        public ProgramGoruntuleme(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum, string baslangic, string bekleme, bool ayni)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;
            _baslangic = baslangic;
            _bekleme = bekleme;
            _ayni = ayni;
        }

        private void ProgramGoruntuleme_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ders", DataPropertyName = "Ad" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınıf", DataPropertyName = "Sinif" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Derslik", DataPropertyName = "SinavYeri" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlangıç", DataPropertyName = "SinavBaslangic" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Bitiş", DataPropertyName = "SinavBitis" });

            TimeSpan baslangicSaat = TimeSpan.Parse(_baslangic);
            DateTime currentTime = GetNextMonday(DateTime.Today) + baslangicSaat;
            TimeSpan dayEnd = new TimeSpan(17, 0, 0);

            // Mevcut sınav bloklarını saklayalım
            List<Tuple<DateTime, DateTime>> bloklar = new List<Tuple<DateTime, DateTime>>();

            // Önceden atanmış sınavları önce ekle
            foreach (var ders in _dersler.Where(d => d.SinavVarMi != false && d.SinavZamani.HasValue))
            {
                DateTime baslangic = ders.SinavZamani.Value;
                DateTime bitis = baslangic.AddMinutes(ders.SinavSuresi ?? 60);
                bloklar.Add(Tuple.Create(baslangic, bitis));

                dataGridView1.Rows.Add(
                    ders.Ad,
                    ders.Sinif,
                    ders.SinavYeri ?? "",
                    baslangic.ToString("dd.MM.yyyy HH:mm"),
                    bitis.ToString("dd.MM.yyyy HH:mm")
                );
            }

            // Yeni zaman atamaları
            foreach (var ders in _dersler.Where(d => d.SinavVarMi != false && (!d.SinavZamani.HasValue || d.SinavZamani.Value == DateTime.MinValue)))
            {
                int sure = ders.SinavSuresi ?? 60;
                DateTime baslangic = currentTime;
                DateTime bitis = baslangic.AddMinutes(sure);

                // Çakışma kontrolü
                while (bloklar.Any(b => (baslangic < b.Item2 && bitis > b.Item1)))
                {
                    baslangic = bloklar.Where(b => baslangic < b.Item2)
                                       .Max(b => b.Item2)
                                       .AddMinutes(int.Parse(_bekleme));
                    bitis = baslangic.AddMinutes(sure);

                    // Gün sonu kontrolü
                    if (bitis.TimeOfDay > dayEnd)
                    {
                        baslangic = baslangic.AddDays(1).Date + baslangicSaat;
                        bitis = baslangic.AddMinutes(sure);
                    }
                }

                // Blokları güncelle
                bloklar.Add(Tuple.Create(baslangic, bitis));
                ders.SinavZamani = baslangic;

                dataGridView1.Rows.Add(
                    ders.Ad,
                    ders.Sinif,
                    ders.SinavYeri ?? "",
                    baslangic.ToString("dd.MM.yyyy HH:mm"),
                    bitis.ToString("dd.MM.yyyy HH:mm")
                );

                currentTime = bitis.AddMinutes(int.Parse(_bekleme));
            }
        }



        // Yardımcı: en yakın Pazartesi
        private DateTime GetNextMonday(DateTime start)
        {
            int daysToAdd = ((int)DayOfWeek.Monday - (int)start.DayOfWeek + 7) % 7;
            return start.AddDays(daysToAdd);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // İsteğe bağlı: form kapatma veya başka işlemler
        }
    }
}
