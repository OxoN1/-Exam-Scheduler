using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersListesiYukle2 : Form
    {
        private List<Ders> _dersler;
        private List<Ogrenci> _ogrenciler;

        public DersListesiYukle2(List<Ders> dersler, List<Ogrenci> ogrenciler)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            this.Load += DersListesiYukle2_Load;

            // Öğrenci seçildiğinde event
            listBox2.SelectedIndexChanged += ListBox2_SelectedIndexChanged;
        }

        private void DersListesiYukle2_Load(object sender, EventArgs e)
        {
            // 🔹 Başlangıçta listBox1'e dışarıdan gelen dersleri yazdır
            listBox1.Items.Clear();
            foreach (var ders in _dersler)
            {
                listBox1.Items.Add($"{ders.Sinif} - {ders.Kod} - {ders.Ad} - {ders.OgretimElemani}");
            }

            // 🔹 listBox2'ye öğrencileri yazdır
            listBox2.Items.Clear();
            foreach (var ogrenci in _ogrenciler)
            {
                listBox2.Items.Add($"{ogrenci.OgrenciNo} - {ogrenci.AdSoyad} - {ogrenci.Sinif} - {ogrenci.AldigiDersler.Count} ders");
            }
        }

        // 🔹 Öğrenci seçildiğinde listBox1 güncellensin
        private void ListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox2.SelectedIndex == -1)
                return;

            string secilen = listBox2.SelectedItem.ToString();
            string ogrNo = secilen.Split('-')[0].Trim();

            var ogrenci = _ogrenciler.FirstOrDefault(o => o.OgrenciNo == ogrNo);
            if (ogrenci != null)
            {
                listBox1.Items.Clear();
                foreach (var dersKod in ogrenci.AldigiDersler)
                {
                    listBox1.Items.Add(dersKod);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Kisitlar kisitlarForm = new Kisitlar();
            kisitlarForm.Show();
            this.Hide();
        }
    }
}
