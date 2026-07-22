using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace cakeShop
{
    public partial class view : Form
    {
        public view()
        {
            InitializeComponent();
        }
        readonly SqlConnection con = new SqlConnection(
           connectionString: @"Data Source=NUJAIM;Initial Catalog=CAKE;Integrated Security=True");

        private void DisplayOrders()
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Missing information..");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "select * from Orders where Id='" + Convert.ToInt32(textBox1.Text) + "'";

                    SqlCommand sql = new SqlCommand(query, con);
                    DataTable dt = new DataTable();
                    SqlDataAdapter adapter = new SqlDataAdapter(sql);
                    //var ds = new DataSet();
                    adapter.Fill(dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        id.Text = dr["Id"].ToString();
                        name.Text = dr["cu_name"].ToString();
                        phone.Text = dr["phone_number"].ToString();
                        location.Text = dr["location"].ToString();
                        date.Text = dr["date"].ToString();
                        size.Text = dr["size"].ToString();
                        filling.Text = dr["filling"].ToString();
                        cover.Text = dr["coverage"].ToString();
                        strata.Text = dr["strata"].ToString();
                        dough.Text = dr["dough"].ToString();
                        price.Text = dr["price"].ToString();
                        id.Visible=true;
                        name.Visible = true;
                        phone.Visible = true;
                        location.Visible = true;
                        date.Visible = true;
                        size.Visible = true;
                        filling.Visible = true;
                        cover.Visible = true;
                        strata.Visible = true;
                        dough.Visible = true;
                        price.Visible = true;

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private void view_Load(object sender, EventArgs e)
        {

        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            home home = new home();
            this.Close();
            home.Show();
        }

        private void RefBtn_Click(object sender, EventArgs e)
        {
            DisplayOrders();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }
    }
}
