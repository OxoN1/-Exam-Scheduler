using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class FormDerslikDuzenle : Form
    {
        private string _bolum;
        string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        string eskiKod;

        public FormDerslikDuzenle(string derslikKodu , string bolum)
        {
          
            InitializeComponent();
            this.Load += FormDerslikDuzenle_Load;
            eskiKod = derslikKodu;
            _bolum = bolum;
        }

        private void FormDerslikDuzenle_Load(object sender, EventArgs e)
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

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM derslik WHERE derslik_kodu=@kod";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kod", eskiKod);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                comboBox1.Text = reader["bolum_adi"]?.ToString() ?? _bolum;
                                textBox2.Text = reader["derslik_kodu"]?.ToString() ?? string.Empty;
                                textBox3.Text = reader["derslik_adi"]?.ToString() ?? string.Empty;
                                textBox4.Text = reader["sira_yapisi"]?.ToString() ?? string.Empty;
                                textBox5.Text = reader["enine_sira"]?.ToString() ?? string.Empty;
                                textBox6.Text = reader["boyuna_sira"]?.ToString() ?? string.Empty;
                            }
                            else
                            {
                                MessageBox.Show("Seçilen derslik bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Giriş validasyonu ve güvenli dönüşümler
            if (!int.TryParse(textBox5.Text.Trim(), out int enineInt))
            {
                MessageBox.Show("Enine sıra sayısını düzgün girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox6.Text.Trim(), out int boyunaInt))
            {
                MessageBox.Show("Boyuna sıra sayısını düzgün girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox4.Text.Trim(), out int sirayapisiInt))
            {
                MessageBox.Show("Sıra yapısını düzgün girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kapasite = (int)(enineInt * boyunaInt * Math.Ceiling(sirayapisiInt / 2.0));

            string query = @"UPDATE derslik 
                             SET bolum_adi=@bolum_adi, derslik_kodu=@derslik_kodu, derslik_adi=@derslik_adi, 
                                 derslik_kapasitesi=@derslik_kapasitesi, enine_sira=@enine_sira, 
                                 boyuna_sira=@boyuna_sira, sira_yapisi=@sira_yapisi
                             WHERE derslik_kodu=@eskiKod";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Null-safe comboBox okutma
                        string bolum = comboBox1.SelectedItem?.ToString() ?? comboBox1.Text ?? _bolum;

                        cmd.Parameters.AddWithValue("@bolum_adi", bolum);
                        cmd.Parameters.AddWithValue("@derslik_kodu", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@derslik_adi", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@derslik_kapasitesi", kapasite);
                        cmd.Parameters.AddWithValue("@enine_sira", enineInt);
                        cmd.Parameters.AddWithValue("@boyuna_sira", boyunaInt);
                        cmd.Parameters.AddWithValue("@sira_yapisi", sirayapisiInt);
                        cmd.Parameters.AddWithValue("@eskiKod", eskiKod);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Derslik başarıyla güncellendi!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme başarısız!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Debug için tam istisna metnini göster
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.ToString(), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Bu dersliği silmek istediğinize emin misiniz?",
                                                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM derslik WHERE derslik_kodu=@kod";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@kod", eskiKod);
                            int silinen = cmd.ExecuteNonQuery();

                            if (silinen > 0)
                            {
                                MessageBox.Show("Derslik silindi!");
                                this.Close();
                            }
                            else
                                MessageBox.Show("Silme başarısız!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
