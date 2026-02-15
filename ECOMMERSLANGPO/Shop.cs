using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMMERSLANGPO
{
    public partial class Shop : Form
    {
        public Shop()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Allcollection allcollection = new Allcollection();
            allcollection.Show();
            Hide();
        }

        private void blogToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Blog blog = new Blog();
            blog.Show();
            Hide();

        }

        private void Shop_Load(object sender, EventArgs e)
        {

        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Brand brand = new Brand();
            brand.Show();
            Hide();
        }

        private void sizeChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sizechart sizechart = new Sizechart();
            sizechart.Show();
            Hide();

        }

        private void howToOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Howtoorder howtoorder = new Howtoorder();
            howtoorder.Show();
            Hide();

        }

        private void brandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            Hide();
        }

        private void blogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop shop = new Shop();
            shop.Show();
            Hide();

        }

        private void contactToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            Hide();
        }

        private void label2_Click_2(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Tshirt tshirt = new Tshirt();
            tshirt.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bottom botton = new Bottom();
            botton.Show();
            Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Hoodies hoodies = new Hoodies();
            hoodies.Show();
            Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Footware footware = new Footware();
            footware.Show();
            Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Accessories accessories = new Accessories();
            accessories.Show();
            Hide();
        }
    }
}
