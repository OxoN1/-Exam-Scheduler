using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;


namespace SinavSistem
{
    public partial class Form3 : Form
    {
        string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Add("Bilgisayar Müh.");
            comboBox1.Items.Add("Yazılım Müh.");
            comboBox1.Items.Add("Elektrik Müh.");
            comboBox1.Items.Add("Elektronik Müh.");
            comboBox1.Items.Add("İnşaat Müh.");

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ad = textBox1.Text.Trim();
            string soyad = textBox2.Text.Trim();
            string eposta = textBox3.Text.Trim();
            string sifre = textBox4.Text.Trim();
            string bolum = comboBox1.SelectedItem.ToString();

            if (ad == "" || soyad == "" || eposta == "" || sifre == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO kullanici (ad, soyad, eposta, sifre, bolum) VALUES (@ad, @soyad, @eposta, @sifre, @bolum)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@soyad", soyad);
                    cmd.Parameters.AddWithValue("@eposta", eposta);
                    cmd.Parameters.AddWithValue("@sifre", sifre);
                    cmd.Parameters.AddWithValue("@bolum", bolum);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Kullanıcı başarıyla eklendi!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ekleme başarısız oldu!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void Form3_Load_1(object sender, EventArgs e)
        {

        }
    }
}
