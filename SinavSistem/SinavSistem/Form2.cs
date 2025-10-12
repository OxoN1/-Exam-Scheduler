using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class Form2 : Form
    {
        private string _bolum;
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
                // Excel'i oku
                var dersler = ExceldenDersleriOku(ofd.FileName);

                if (dersler.Count == 0)
                {
                    MessageBox.Show("Excel dosyasında uygun ders bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Yeni formu aç ve listeyi gönder
                DersListesiYukle dersListesiForm = new DersListesiYukle(dersler);
                dersListesiForm.Show();
            }
        }

        private List<Ders> ExceldenDersleriOku(string dosyaYolu)
        {
            List<Ders> dersler = new List<Ders>();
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

                    // Satır tamamen boşsa atla
                    if (string.IsNullOrEmpty(colA) && string.IsNullOrEmpty(colB) && string.IsNullOrEmpty(colC))
                        continue;

                    // "Sınıf" yazıyorsa aktif sınıfı güncelle
                    if (colA.Contains("Sınıf") || colA.Contains("SEÇ"))
                    {
                        aktifSinif = colA;
                        continue;
                    }

                    // Başlık satırlarını atla
                    if (colA.Contains("DERS KODU") || colB.Contains("DERSİN ADI"))
                        continue;



                    // Gerçek ders satırı (Ders kodu boş değilse)
                    if (!string.IsNullOrEmpty(colA))
                    {
                        dersler.Add(new Ders
                        {
                            Sinif = aktifSinif,
                            Kod = colA,
                            Ad = colB,
                            OgretimElemani = colC
                        });
                    }
                }
            }

            return dersler;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (_bolum.ToLower() == "admin")
            {
                button4.Visible = true;
            }
            else
            {
                button4.Visible = false;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 eklemeFormu = new Form3();
            eklemeFormu.ShowDialog();
        }
    }

    public class Ders
    {
        public string Sinif { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string OgretimElemani { get; set; }
    }
}
