using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;

namespace SinavSistem
{
    public partial class DersListesiYukle : Form
    {
        private List<Ders> _dersler; // Dışarıdan gelen ders listesi

        public DersListesiYukle(List<Ders> dersler)
        {
            InitializeComponent();
            ExcelPackage.License.SetNonCommercialOrganization("KOU");
            _dersler = dersler;
            this.Load += DersListesiYukle_Load;
        }

        private void DersListesiYukle_Load(object sender, EventArgs e)
        {
            if (_dersler != null && _dersler.Count > 0)
            {
                listBox1.Items.Clear();
                foreach (var ders in _dersler)
                {
                    listBox1.Items.Add($"{ders.Sinif} - {ders.Kod} - {ders.Ad} - {ders.OgretimElemani}");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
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

                string dosyaYolu = openFileDialog.FileName;
                var ogrenciler = new List<Ogrenci>();

                using (var package = new ExcelPackage(new FileInfo(dosyaYolu)))
                {
                    var ws = package.Workbook.Worksheets.First(); // İlk sayfa
                    int rowCount = ws.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++) // Başlık satırını atla
                    {
                        string ogrNo = ws.Cells[row, 1].Text.Trim();
                        string adSoyad = ws.Cells[row, 2].Text.Trim();
                        string sinif = ws.Cells[row, 3].Text.Trim();
                        string dersKod = ws.Cells[row, 4].Text.Trim();

                        if (string.IsNullOrEmpty(ogrNo) || string.IsNullOrEmpty(dersKod))
                            continue;

                        // Öğrenciyi listede ara
                        var ogrenci = ogrenciler.FirstOrDefault(o => o.OgrenciNo == ogrNo);

                        if (ogrenci == null)
                        {
                            // Öğrenci yoksa oluştur ve listeye ekle
                            ogrenci = new Ogrenci
                            {
                                OgrenciNo = ogrNo,
                                AdSoyad = adSoyad,
                                Sinif = sinif
                            };
                            ogrenciler.Add(ogrenci);
                        }

                        // Ders kodunu ekle (tekrar eklenmesin)
                        if (!ogrenci.AldigiDersler.Contains(dersKod))
                        {
                            ogrenci.AldigiDersler.Add(dersKod);
                        }
                    }
                }

                // Dışarıdan gelen dersler listesi hala gönderiliyor
                DersListesiYukle2 yeniForm = new DersListesiYukle2(_dersler, ogrenciler);
                yeniForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excel dosyası okunurken hata oluştu:\n{ex.Message}",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Öğrenci veri sınıfı
    public class Ogrenci
    {
        public string OgrenciNo { get; set; }
        public string AdSoyad { get; set; }
        public string Sinif { get; set; }
        public List<string> AldigiDersler { get; set; } = new List<string>(); // Sadece ders kodları
    }
}
