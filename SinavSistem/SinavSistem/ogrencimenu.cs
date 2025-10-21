using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SinavSistem
{
    public partial class ogrencimenu : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ogrenci> _uniqueOgrenciler; // Eklendi: Tekil öğrenciler için
        private List<Ogrenci> _aramaSonucuOgrenciler; // Arama sonrası gösterilen öğrenciler
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";

        public ogrencimenu(string bolum)
        {
            InitializeComponent();
            _bolum = bolum;
            _ogrenciler = new List<Ogrenci>();

            this.Load += ogrencimenu_Load;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
        }

        private void ogrencimenu_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            _ogrenciler = OgrencileriVeritabanindanGetir(_bolum);

            // Öğrencileri öğrenci numarasına göre tekilleştir
            _uniqueOgrenciler = _ogrenciler
                .GroupBy(o => new { o.OgrenciNo, o.Bolum })
                .Select(g => new Ogrenci
                {
                    OgrenciNo = g.Key.OgrenciNo,
                    AdSoyad = g.First().AdSoyad,
                    Sinif = g.First().Sinif,
                    Bolum = g.Key.Bolum,
                    AldigiDersler = g.SelectMany(x => x.AldigiDersler).Distinct().ToList()
                })
                .ToList();

            _aramaSonucuOgrenciler = _uniqueOgrenciler; // Varsayılan olarak tüm öğrenciler

            foreach (var ogrenci in _aramaSonucuOgrenciler)
            {
                listBox1.Items.Add($"{ogrenci.AdSoyad} ({ogrenci.OgrenciNo}) - {ogrenci.Bolum}");
            }

            if (_aramaSonucuOgrenciler.Count == 0)
            {
                listBox1.Items.Add("Hiç öğrenci bulunamadı.");
            }

            this.Text = $"Öğrenci Menüsü - Toplam: {listBox1.Items.Count}";
        }

        private List<Ogrenci> OgrencileriVeritabanindanGetir(string bolum)
        {
            var ogrenciler = new List<Ogrenci>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = bolum == "admin"
                    ? "SELECT ogrenciNo, adSoyad, sinif, bolum, ders FROM ogrenciler"
                    : "SELECT ogrenciNo, adSoyad, sinif, bolum, ders FROM ogrenciler WHERE bolum = @bolum";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    if (bolum != "admin")
                        cmd.Parameters.AddWithValue("@bolum", bolum);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var dersler = reader["ders"].ToString().Split(',').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                            ogrenciler.Add(new Ogrenci
                            {
                                OgrenciNo = reader["ogrenciNo"].ToString(),
                                AdSoyad = reader["adSoyad"].ToString(),
                                Sinif = reader["sinif"].ToString(),
                                Bolum = reader["bolum"].ToString(),
                                AldigiDersler = dersler
                            });
                        }
                    }
                }
            }
            return ogrenciler;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;

            if (listBox1.SelectedItem.ToString().StartsWith("Hiç öğrenci"))
                return;

            listBox2.Items.Clear();

            // Seçilen öğrenci arama sonucu listesinden alınmalı!
            var secilenOgrenci = _aramaSonucuOgrenciler[listBox1.SelectedIndex];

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
                    string query = "SELECT ad FROM dersler WHERE kod = @kod";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kod", kod);
                        var dersAdi = cmd.ExecuteScalar() as string;
                        string satir = $"{kod}\t{secilenOgrenci.Bolum}";
                        if (!string.IsNullOrEmpty(dersAdi))
                        {
                            satir += $"\t{dersAdi}";
                        }
                        else
                        {
                            satir += "\tİsim bulunamadı";
                        }
                        listBox2.Items.Add(satir);
                    }
                }
            }
        }

        private void AraOgrenci()
        {
            string arananNo = textBox1.Text.Trim();

            listBox1.Items.Clear();

            _aramaSonucuOgrenciler = _uniqueOgrenciler
                .Where(o => o.OgrenciNo.Contains(arananNo))
                .ToList();

            if (_aramaSonucuOgrenciler.Count == 0)
            {
                listBox1.Items.Add("Öğrenci bulunamadı.");
            }
            else
            {
                foreach (var ogrenci in _aramaSonucuOgrenciler)
                {
                    listBox1.Items.Add($"{ogrenci.AdSoyad} ({ogrenci.OgrenciNo}) - {ogrenci.Bolum}");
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
