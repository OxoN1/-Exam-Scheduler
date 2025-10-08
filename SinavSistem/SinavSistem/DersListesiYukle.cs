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
    public partial class DersListesiYukle : Form
    {
        public DersListesiYukle()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DersListesiYukle2 dersListesiYukle2Form = new DersListesiYukle2();
            dersListesiYukle2Form.Show();
            this.Hide();
        }
    }
}
