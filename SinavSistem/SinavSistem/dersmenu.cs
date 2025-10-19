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

        public dersmenu(List<Ders> dersler, string bolum)
        {
            InitializeComponent();
            _dersler = dersler;
            _bolum = bolum;

            this.Load += dersmenu_Load;

            listBox1.HorizontalScrollbar = true;

            int maxWidth = 0;
            using (Graphics g = listBox1.CreateGraphics())
            {
                foreach (var item in listBox1.Items)
                {
                    int width = (int)g.MeasureString(item.ToString(), listBox1.Font).Width;
                    if (width > maxWidth) maxWidth = width;
                }
            }
            listBox1.HorizontalExtent = maxWidth;
        }

        private void dersmenu_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (_dersler == null || _dersler.Count == 0)
            {
                listBox1.Items.Add("Ders bulunamadı.");
                return;
            }


            foreach (var ders in _dersler)
            {
                // Okunabilir format: Kod - Hoca - Ders
                string dersMetni = $"{ders.Sinif} - {ders.Kod} - {ders.OgretimElemani} - {ders.Ad}";
                listBox1.Items.Add(dersMetni);
            }
        }

        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return;

            if (listBox1.SelectedItem.ToString().StartsWith("Hiç ders"))
                return;

            listBox2.Items.Clear();

            // Seçilen ders kodunu al
            var secilenDersKod = _dersler[listBox1.SelectedIndex].Kod;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ogrenciNo, adSoyad FROM ogrenciler WHERE FIND_IN_SET(@kod, ders)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", secilenDersKod);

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
                            listBox2.Items.Add($"{ogrNo} - {adSoyad}");
                        }
                    }
                }
            }
        }

    }
}
