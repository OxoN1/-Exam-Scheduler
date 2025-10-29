using System;
using System.Collections.Generic;
using System.Drawing;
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

            // Var olan designer öğesi comboBox1 kullanılsın.
            if (comboBox1 != null)
            {
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(new object[] { "Vize", "Final", "Bütünleme" });
                comboBox1.SelectedIndex = 0;
            }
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
            DateTime programBaslangicTarihi = dateTimePickerBaslangic.Value.Date;
            DateTime programBitisTarihi = dateTimePickerBitis.Value.Date;

            // textBox3.Text geçerli bir sayı mı kontrol et
            if (!int.TryParse(sureText, out int sure))
            {
                MessageBox.Show("Lütfen geçerli bir sınav süresi girin.");
                return;
            }

            // Tarih doğrulaması
            if (programBitisTarihi < programBaslangicTarihi)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            // _dersler listesindeki tüm derslerin SinavSuresi değerini güncelle
            foreach (var ders in _dersler)
            {
                ders.SinavSuresi = sure;
            }

            // Seçilen sınav türü (designer combobox kullanılıyor)
            string sinavTur = "Vize";
            if (comboBox1 != null && comboBox1.SelectedItem != null)
                sinavTur = comboBox1.SelectedItem.ToString();

            // Seçilen günleri al
            List<DayOfWeek> secilenGunler = new List<DayOfWeek>();
            if (checkBoxPazartesi.Checked) secilenGunler.Add(DayOfWeek.Monday);
            if (checkBoxSali.Checked) secilenGunler.Add(DayOfWeek.Tuesday);
            if (checkBoxCarsamba.Checked) secilenGunler.Add(DayOfWeek.Wednesday);
            if (checkBoxPersembe.Checked) secilenGunler.Add(DayOfWeek.Thursday);
            if (checkBoxCuma.Checked) secilenGunler.Add(DayOfWeek.Friday);
            if (checkBoxCumartesi.Checked) secilenGunler.Add(DayOfWeek.Saturday);
            if (checkBoxPazar.Checked) secilenGunler.Add(DayOfWeek.Sunday);

            // En az bir gün seçilmiş olmalı
            if (secilenGunler.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir gün seçin!");
                return;
            }

            // DersDuzenleme formunu aç ve değerleri aktar (program başlangıç/bitiş tarihleri ile)
            DersDuzenleme dersDuzenlemeForm = new DersDuzenleme(
                _dersler,
                _ogrenciler,
                _bolum,
                baslangic,
                bekleme,
                ayni,
                sureText,
                bitis,
                sinavTur,
                secilenGunler,
                programBaslangicTarihi,
                programBitisTarihi);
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
