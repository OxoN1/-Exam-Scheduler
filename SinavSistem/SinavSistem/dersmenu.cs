using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class dersmenu : Form
    {
        private List<Ders> _dersler;
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";

        private Dictionary<int, string> _listBox1IndexToKod = new(); // index -> kod eşlemesi
        private Dictionary<string, List<string>> _kodToBolumler = new(); // kod -> bölümler

        public dersmenu(string bolum)
        {
            InitializeComponent();
            _bolum = bolum;
            _dersler = new List<Ders>();

            this.Load += dersmenu_Load;
            listBox1.HorizontalScrollbar = true;
        }

        private void dersmenu_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            _dersler = DersleriVeritabanindanGetir(_bolum);

            if (_dersler == null || _dersler.Count == 0)
            {
                listBox1.Items.Add("Ders bulunamadı.");
                return;
            }

            // Kodlara göre grupla ve bölümleri topla
            _kodToBolumler = _dersler
                .GroupBy(d => d.Kod)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(d => d.Bolum).Distinct().ToList()
                );

            _listBox1IndexToKod.Clear();
            int idx = 0;
            int maxWidth = 0;
            using (Graphics g = listBox1.CreateGraphics())
            {
                foreach (var kvp in _kodToBolumler)
                {
                    string kod = kvp.Key;
                    var ders = _dersler.First(d => d.Kod == kod); // Diğer alanlar için örnek ders
                    string bolumler = string.Join(", ", kvp.Value);
                    string dersMetni = $"{ders.Sinif} - {kod} - {ders.OgretimElemani} - {ders.Ad} - {bolumler}";
                    listBox1.Items.Add(dersMetni);
                    _listBox1IndexToKod[idx++] = kod;

                    int width = (int)g.MeasureString(dersMetni, listBox1.Font).Width;
                    if (width > maxWidth) maxWidth = width;
                }
            }
            listBox1.HorizontalExtent = maxWidth;
        }

        private List<Ders> DersleriVeritabanindanGetir(string bolum)
        {
            var dersler = new List<Ders>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query;
                if (bolum == "admin")
                    query = "SELECT sinif, kod, ad, ogretimElemani, bolum FROM dersler";
                else
                    query = "SELECT sinif, kod, ad, ogretimElemani, bolum FROM dersler WHERE bolum = @bolum";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    if (bolum != "admin")
                        cmd.Parameters.AddWithValue("@bolum", bolum);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dersler.Add(new Ders
                            {
                                Sinif = reader["sinif"].ToString(),
                                Kod = reader["kod"].ToString(),
                                Ad = reader["ad"].ToString(),
                                OgretimElemani = reader["ogretimElemani"].ToString(),
                                Bolum = reader["bolum"].ToString()
                            });
                        }
                    }
                }
            }
            return dersler;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;

            if (listBox1.SelectedItem.ToString().StartsWith("Hiç ders"))
                return;

            listBox2.Items.Clear();

            // Seçilen kodu bul
            string secilenKod = _listBox1IndexToKod[listBox1.SelectedIndex];
            // O koda ait tüm bölümleri bul
            var bolumler = _kodToBolumler[secilenKod];

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Bölümleri parametre olarak ekle
                string bolumParams = string.Join(",", bolumler.Select((b, i) => $"@bolum{i}"));
                string query = $"SELECT ogrenciNo, adSoyad, bolum FROM ogrenciler WHERE FIND_IN_SET(@kod, ders) AND bolum IN ({bolumParams})";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", secilenKod);
                    for (int i = 0; i < bolumler.Count; i++)
                        cmd.Parameters.AddWithValue($"@bolum{i}", bolumler[i]);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            listBox2.Items.Add("Bu dersi alan öğrenci bulunamadı.");
                            return;
                        }

                        while (reader.Read())
                        {
                            string ogrNo = reader["ogrenciNo"].ToString();
                            string adSoyad = reader["adSoyad"].ToString();
                            string bolum = reader["bolum"].ToString();
                            listBox2.Items.Add($"{ogrNo} - {adSoyad} - {bolum}");
                        }
                    }
                }
            }
        }
    }
}
