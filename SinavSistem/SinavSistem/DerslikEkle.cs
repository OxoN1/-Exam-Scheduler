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
        string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=12345;";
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


        private void button1_Click(object sender, EventArgs e)
        {
            string bolum = comboBox1.SelectedItem.ToString();
            string derslikkodu = textBox2.Text.Trim();
            string derslikadi = textBox3.Text.Trim();
            string kapasite = textBox4.Text.Trim();
            string enine = textBox5.Text.Trim();
            string boyuna = textBox6.Text.Trim();

            if (derslikkodu == "" || derslikadi == "" || kapasite == "" || enine == "" || boyuna == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO derslik (bolum_adi, derslik_kodu, derslik_adi, derslik_kapasitesi, enine_sira, boyuna_sira)VALUES (@bolum_adi, @derslik_kodu, @derslik_adi, @derslik_kapasitesi, @enine_sira, @boyuna_sira)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bolum_adi", bolum);
                        cmd.Parameters.AddWithValue("@derslik_kodu", derslikkodu);
                        cmd.Parameters.AddWithValue("@derslik_adi", derslikadi);
                        cmd.Parameters.AddWithValue("@derslik_kapasitesi", Convert.ToInt32(kapasite));
                        cmd.Parameters.AddWithValue("@enine_sira", Convert.ToInt32(enine));
                        cmd.Parameters.AddWithValue("@boyuna_sira", Convert.ToInt32(boyuna));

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
