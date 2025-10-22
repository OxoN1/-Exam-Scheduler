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
            // Form boyutlandırma olaylarını ayarla
            this.Resize += DersListesiYukle2_Resize;
            ArrangeControls();
        }

        private void DersListesiYukle2_Resize(object sender, EventArgs e)
        {
            ArrangeControls();
        }

        private void ArrangeControls()
        {
            // Form boyutuna göre kontrolleri yeniden düzenle
            int padding = 50;
            int buttonWidth = 200;
            int buttonHeight = 300;
            int spacing = 50;

            // Sol buton
            button1.Location = new Point(padding, (this.ClientSize.Height - buttonHeight) / 2);
            button1.Size = new Size(buttonWidth, buttonHeight);

            // Sağ buton
            button2.Location = new Point(this.ClientSize.Width - buttonWidth - padding, (this.ClientSize.Height - buttonHeight) / 2);
            button2.Size = new Size(buttonWidth, buttonHeight);

            // Alt buton
            button3.Location = new Point((this.ClientSize.Width - button3.Width) / 2, this.ClientSize.Height - 80);
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            Kisitlar kisitlarForm = new Kisitlar(_dersler, _ogrenciler, _bolum);
            kisitlarForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ogrencimenu ogrencimenuForm = new ogrencimenu(_bolum);
            ogrencimenuForm.Show();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            dersmenu dersmenuForm = new dersmenu(_bolum);
            dersmenuForm.Show();
        }
    }
}
