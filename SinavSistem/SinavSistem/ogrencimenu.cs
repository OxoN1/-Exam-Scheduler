using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class ogrencimenu : Form
    {
        private List<Ders> _dersler;
        private List<Ogrenci> _ogrenciler;
        private string _bolum;

        public ogrencimenu(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;

            this.Load += ogrencimenu_Load;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
        }

        private void ogrencimenu_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            // Tüm öğrencileri listBox1'e ekle
            foreach (var ogrenci in _ogrenciler)
            {
                listBox1.Items.Add($"{ogrenci.AdSoyad} ({ogrenci.OgrenciNo})");
            }

            if (_ogrenciler.Count == 0)
            {
                listBox1.Items.Add("Hiç öğrenci bulunamadı.");
            }

			// Başlıkta toplam satır sayısını göster
			this.Text = $"Öğrenci Menüsü - Toplam: {listBox1.Items.Count}";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;

            // Eğer liste boş uyarı metnini gösteriyorsa işlem yapma
            if (listBox1.SelectedItem.ToString().StartsWith("Hiç öğrenci"))
                return;

            listBox2.Items.Clear();

            // Seçilen öğrenci nesnesini bul
            var secilenOgrenci = _ogrenciler[listBox1.SelectedIndex];

            if (secilenOgrenci.AldigiDersler == null || secilenOgrenci.AldigiDersler.Count == 0)
            {
                listBox2.Items.Add("Bu öğrencinin aldığı ders bulunamadı.");
                return;
            }

            // Öğrencinin aldığı dersleri listBox2’ye ekle
            foreach (var ders in secilenOgrenci.AldigiDersler)
            {
                listBox2.Items.Add(ders);
            }
        }
    }
}
