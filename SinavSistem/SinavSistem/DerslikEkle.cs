using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SinavSistem
{


    public partial class DerslikEkle : Form
    {
        private string _bolum;
        string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        public DerslikEkle(string bolum)
        {
            InitializeComponent();
            this.Load += DerslikEkle_Load;
            _bolum = bolum;
        }

        private void DerslikEkle_Load(object sender, EventArgs e)
        {
            if (_bolum == "admin")
            {
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox1.Items.Add("Bilgisayar Müh.");
                comboBox1.Items.Add("Yazılım Müh.");
                comboBox1.Items.Add("Elektrik Müh.");
                comboBox1.Items.Add("Elektronik Müh.");
                comboBox1.Items.Add("İnşaat Müh.");
            }
            else
            {
                comboBox1.Items.Add(_bolum);
            }

                comboBox1.SelectedIndex = 0;

            GuncelleDerslikListesi();
        }

        private void GuncelleDerslikListesi()
        {
            listBox1.Items.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query;

                // Eğer admin ise tüm derslikleri listele
                if (_bolum == "admin")
                {
                    query = "SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi, enine_sira, boyuna_sira FROM derslik";
                }
                else
                {
                    query = "SELECT bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi, enine_sira, boyuna_sira " +
                            "FROM derslik WHERE bolum_adi = @bolum";
                }

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (_bolum != "admin")
                        cmd.Parameters.AddWithValue("@bolum", _bolum);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string derslik = $"Bölüm: {reader["bolum_adi"]}, Kod: {reader["derslik_kodu"]}, Adı: {reader["derslik_adi"]}, Kapasite: {reader["derslik_kapasitesi"]}, " +
                                             $"Enine Sıra: {reader["enine_sira"]}, Boyuna Sıra: {reader["boyuna_sira"]}";
                            listBox1.Items.Add(derslik);
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir derslik seçin!");
                return;
            }

            string seciliSatir = listBox1.SelectedItem.ToString();
            string derslikKodu = null;
            var parts = seciliSatir.Split(',');
            foreach (var p in parts)
            {
                if (p.Contains("Kod:"))
                {
                    derslikKodu = p.Replace("Kod:", "").Trim();
                    break;
                }
            }

            FormDerslikDuzenle duzenleForm = new FormDerslikDuzenle(derslikKodu , _bolum);
            duzenleForm.ShowDialog();

            GuncelleDerslikListesi();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string bolum = comboBox1.SelectedItem.ToString();
            string derslikkodu = textBox2.Text.Trim();
            string derslikadi = textBox3.Text.Trim();
            string sirayapisi = textBox4.Text.Trim();
            string enine = textBox5.Text.Trim();
            string boyuna = textBox6.Text.Trim();
            string kapasiteManuel = textBox7.Text.Trim();

            if (derslikkodu == "" || derslikadi == "" || sirayapisi == "" || enine == "" || boyuna == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO derslik (bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi, enine_sira, boyuna_sira ,sira_yapisi)VALUES (@bolum_adi, @derslik_kodu, @derslik_adi, @derslik_kapasitesi, @enine_sira, @boyuna_sira,@sira_yapisi)";

                    int enineInt = int.TryParse(enine, out int a) ? a : 0;
                    int boyunaInt = int.TryParse(boyuna, out int b) ? b : 0;
                    int sirayapisiInt = int.TryParse(sirayapisi, out int s) ? s : 0;

                    // Manuel kapasite girildiyse onu kullan, girilmediyse otomatik hesapla
                    int kapasite;
                    if (!string.IsNullOrEmpty(kapasiteManuel) && int.TryParse(kapasiteManuel, out int k))
                    {
                        kapasite = k;
                    }
                    else
                    {
                        kapasite = (int)(enineInt * boyunaInt * Math.Ceiling(sirayapisiInt / 2.0));
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bolum_adi", bolum);
                        cmd.Parameters.AddWithValue("@derslik_kodu", derslikkodu);
                        cmd.Parameters.AddWithValue("@derslik_adi", derslikadi);
                        cmd.Parameters.AddWithValue("@derslik_kapasitesi", kapasite);
                        cmd.Parameters.AddWithValue("@enine_sira", Convert.ToInt32(enine));
                        cmd.Parameters.AddWithValue("@boyuna_sira", Convert.ToInt32(boyuna));
                        cmd.Parameters.AddWithValue("@sira_yapisi", Convert.ToInt32(sirayapisi));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Derslik başarıyla eklendi!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Derslik eklenemedi!");
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void DerslikEkle_Load_1(object sender, EventArgs e)
        {

        }
    }
}
