namespace ECOMMERSLANGPO
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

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

        private void contactToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            Hide();
        }
    }
}
