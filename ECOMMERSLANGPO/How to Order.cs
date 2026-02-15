using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMMERSLANGPO
{
    public partial class Howtoorder : Form
    {
        public Howtoorder()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void contactToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            Hide();
        }

        private void brandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            Hide();

        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Brand brand = new Brand();
            brand.Show();
            Hide();
        }

        private void blogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop shop = new Shop();
            shop.Show();
            Hide();

        }

        private void blogToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Blog blog = new Blog();
            blog.Show();
            Hide();

        }

        private void howToOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Howtoorder howtoorder = new Howtoorder();
            howtoorder.Show();
            Hide();

        }

        private void sizeChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sizechart sizechart = new Sizechart();
            sizechart.Show();
            Hide();
        }

        private void Login_Click(object sender, EventArgs e)
        {

        }
    }
}
