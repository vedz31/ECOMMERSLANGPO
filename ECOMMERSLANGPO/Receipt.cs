using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace ECOMMERSLANGPO
{
    public partial class Receipt : Form
    {

        public Receipt(string sizeValue, string paymentValue)
        {
            InitializeComponent();
            lblSize.Text = "Item Size: " + sizeValue;
            lblPayment.Text = "Payment: " + paymentValue;

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Checkout checkout = new Checkout();
            checkout.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Tshirt tshirt = new Tshirt();
            tshirt.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            Hide();
        }

        private void Receipt_Load(object sender, EventArgs e)
        {

            lblprice.Text = "₱650";
            lblShipping.Text = "Shipping: ₱50";
            lblTotal.Text = "Total: ₱700";
            lblSub.Text = "Subtotal: 650";
        }

        private void lblPayment_Click(object sender, EventArgs e)
        {

        }
    }
}
