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
    }
}
