using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class Kisitlar : Form
    {
        private List<Ders> _dersler;
        private List<Ogrenci> _ogrenciler;
        private string _bolum;

        public Kisitlar(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;
        }

        private void Kisitlar_Load(object sender, EventArgs e)
        {

            textBox1.Text = "08:00";
            checkBox1.Checked = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // TextBox ve CheckBox değerlerini al
            string baslangic = textBox1.Text;
            string bekleme = textBox2.Text;
            bool ayni = checkBox1.Checked;
            string sureText = textBox3.Text;
            string bitis = textBox4.Text;

            // textBox3.Text geçerli bir sayı mı kontrol et
            if (!int.TryParse(sureText, out int sure))
            {
                MessageBox.Show("Lütfen geçerli bir sınav süresi girin.");
                return;
            }

            // _dersler listesindeki tüm derslerin SinavSuresi değerini güncelle
            foreach (var ders in _dersler)
            {
                ders.SinavSuresi = sure;
            }

            // DersDuzenleme formunu aç ve değerleri aktar
            DersDuzenleme dersDuzenlemeForm = new DersDuzenleme(_dersler, _ogrenciler, _bolum, baslangic, bekleme, ayni, sureText, bitis);
            dersDuzenlemeForm.Show();

            this.Hide();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
