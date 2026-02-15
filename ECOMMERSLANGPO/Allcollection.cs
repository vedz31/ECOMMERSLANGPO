using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMMERSLANGPO
{
    public partial class Allcollection : Form
    {
        public Allcollection()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Shop shop = new Shop();
            shop.Show();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
