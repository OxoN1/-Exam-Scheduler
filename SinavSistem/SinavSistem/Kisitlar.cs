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
    public partial class Kisitlar : Form
    {
        public Kisitlar()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DersDuzenleme dersDuzenlemeForm = new DersDuzenleme();
            dersDuzenlemeForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProgramGoruntuleme programGoruntulemeForm = new ProgramGoruntuleme();
            programGoruntulemeForm.Show();

            this.Hide();
        }
    }
}
