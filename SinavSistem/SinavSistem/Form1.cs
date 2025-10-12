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
                MessageBox.Show("Lütfen e-posta ve þifre giriniz!");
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
                        MessageBox.Show("E-posta veya þifre hatalý!");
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

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
