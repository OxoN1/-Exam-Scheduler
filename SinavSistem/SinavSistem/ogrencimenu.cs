using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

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

        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;

            if (listBox1.SelectedItem.ToString().StartsWith("Hiç öğrenci"))
                return;

            listBox2.Items.Clear();

            var secilenOgrenci = _ogrenciler[listBox1.SelectedIndex];

            if (secilenOgrenci.AldigiDersler == null || secilenOgrenci.AldigiDersler.Count == 0)
            {
                listBox2.Items.Add("Bu öğrencinin aldığı ders bulunamadı.");
                return;
            }

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                foreach (var kod in secilenOgrenci.AldigiDersler)
                {
                    // dersKod bir string mi yoksa Ders objesi mi kontrol et
                    string query = "SELECT ad FROM dersler WHERE kod = @kod";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kod", kod);
                        var dersAdi = cmd.ExecuteScalar() as string;
                        if (!string.IsNullOrEmpty(dersAdi))
                        {
                            listBox2.Items.Add($"{kod} - {dersAdi}");
                        }
                        else
                        {
                            listBox2.Items.Add($"{kod} - İsim bulunamadı");
                        }
                    }
                }
            }
        }

        private void AraOgrenci()
        {
            string arananNo = textBox1.Text.Trim();

            listBox1.Items.Clear();

            var bulunanlar = _ogrenciler
                .Where(o => o.OgrenciNo.Contains(arananNo))
                .ToList();

            if (bulunanlar.Count == 0)
            {
                listBox1.Items.Add("Öğrenci bulunamadı.");
            }
            else
            {
                foreach (var ogrenci in bulunanlar)
                {
                    listBox1.Items.Add($"{ogrenci.AdSoyad} ({ogrenci.OgrenciNo})");
                }
            }

   
            this.Text = $"Öğrenci Menüsü - Toplam: {listBox1.Items.Count}";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            AraOgrenci();
        }
    }
}
