using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cakeShop
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            product product = new product();
            product.Show();
            this.Hide();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            order order = new order();
            order.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            view view = new view();
            view.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bill b = new bill();
            b.Show();
            this.Hide();
        }
    }
}
