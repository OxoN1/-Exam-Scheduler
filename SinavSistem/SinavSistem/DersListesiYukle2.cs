using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersListesiYukle2 : Form
    {
        private List<Ders> _dersler;
        private List<Ogrenci> _ogrenciler;
        private string _bolum;

        public DersListesiYukle2(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum)
        {
            InitializeComponent();
            _dersler = dersler;
            _ogrenciler = ogrenciler;
            _bolum = bolum;
            this.Load += DersListesiYukle2_Load;

        }

        private void DersListesiYukle2_Load(object sender, EventArgs e)
        {
           
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            Kisitlar kisitlarForm = new Kisitlar(_dersler, _ogrenciler, _bolum);
            kisitlarForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ogrencimenu ogrencimenuForm = new ogrencimenu(_dersler,_ogrenciler,_bolum);
            ogrencimenuForm.Show();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            dersmenu dersmenuForm = new dersmenu(_dersler,_bolum);
            dersmenuForm.Show();
        }
    }
}
