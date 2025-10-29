using MySql.Data.MySqlClient;

namespace SinavSistem
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();

            if (email == "" || sifre == "")
            {
                MessageBox.Show("L�tfen e-posta ve �ifre giriniz!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT * FROM kullanici WHERE eposta = @eposta AND sifre = @sifre";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@eposta", email);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string bolum = reader["bolum"].ToString();
                        Form2 anaMenu = new Form2(bolum);
                        anaMenu.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("E-posta veya �ifre hatal�!");
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form boyutlandırma olaylarını ayarla
            this.Resize += Form1_Resize;
            CenterControls();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            // Kontrolleri formun ortasına yerleştir
            int centerX = (this.ClientSize.Width - textBox1.Width) / 2;
            int centerY = (this.ClientSize.Height - 120) / 2; // 120 = toplam yükseklik

            textBox1.Location = new Point(centerX, centerY);
            textBox2.Location = new Point(centerX, centerY + 50);
            button1.Location = new Point(centerX + (textBox1.Width - button1.Width) / 2, centerY + 100);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
