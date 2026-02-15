using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMMERSLANGPO
{
    public partial class Checkout : Form
    {

        public Checkout()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Checkout_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Tshirt tshirt = new Tshirt();
            tshirt.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string size = "";
            string payment = "";

            if (radioButton1.Checked) size = "Small";
            else if (radioButton2.Checked) size = "Medium";
            else if (radioButton3.Checked) size = "Large";
            else if (radioButton4.Checked) size = "XL";
            else if (radioButton5.Checked) size = "2XL";

            if (rbcod.Checked) payment = "Cash on Delivery";
            else if (rbmaya.Checked) payment = "Maya";
            else if (rbgcash.Checked) payment = "Gcash";

            Receipt receipt = new Receipt(size,payment);
            receipt.Show();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void grpSize_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}
