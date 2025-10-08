using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersListesiYukle2 : Form
    {
        public DersListesiYukle2()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Kisitlar kisitlarForm = new Kisitlar();
            kisitlarForm.Show();
            this.Hide();
        }
    }
}
