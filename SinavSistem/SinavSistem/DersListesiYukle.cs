using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersListesiYukle : Form
    {
        private List<Ders> _dersler;

        public DersListesiYukle(List<Ders> dersler)
        {
            InitializeComponent();

            _dersler = dersler;

            // Listeyi form yüklendiğinde göstermek için
            this.Load += DersListesiYukle_Load;
        }

        private void DersListesiYukle_Load(object sender, EventArgs e)
        {
            if (_dersler != null && _dersler.Count > 0)
            {
                // Örneğin bir ListBox eklediysen
                foreach (var ders in _dersler)
                {
                    listBox1.Items.Add($"{ders.Sinif} - {ders.Kod} - {ders.Ad} - {ders.OgretimElemani}");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DersListesiYukle2 dersListesiYukle2Form = new DersListesiYukle2();
            dersListesiYukle2Form.Show();
            this.Hide();
        }
    }
}
