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
    public partial class order : Form
    {
        public order()
        {
            InitializeComponent();
            DisplayOrders();
        }
        readonly SqlConnection con = new SqlConnection(
            connectionString: @"Data Source=NUJAIM;Initial Catalog=CAKE;Integrated Security=True");

        private void DisplayOrders()
        {
            try
            {
                con.Open();
                string query = "select * from Orders";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                SqlCommandBuilder sql = new SqlCommandBuilder(adapter);
                var ds = new DataSet();
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                con.Close();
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
        private void order_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cAKEDataSet2.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter1.Fill(this.cAKEDataSet3.Orders);
            // TODO: This line of code loads data into the 'cAKEDataSet1.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter.Fill(this.cAKEDataSet1.Orders);

        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            home home = new home();
            home.Show();
            this.Close();
        }

        private void date_ValueChanged(object sender, EventArgs e)
        {
            date.MinDate = DateTime.Now;
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (id.Text == "" || name.Text == "" || phone.Text == "" || location.Text == ""
                    || date.Value.Date == null || size.Text == "" || filling.Text == "" || cover.Text == ""
                    || strata.Text == "" || dough.Text == "" || price.Text == "") 
                {
                    MessageBox.Show("Missing information...");
                }
                else
                {
                    con.Open();
                    string query = "insert into Orders values('"+ id.Text+"','" + name.Text +
                        "','" + Convert.ToInt64(phone.Text) + "','" + location.Text + "',"+"@date"+",'" +Convert.ToInt32(size.Text)+ "','" +
                        filling.Text + "','" + cover.Text + "','" + Convert.ToInt32(strata.Text) + "','" +
                        dough.Text + "','" + Convert.ToDecimal(price.Text) + "')";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@date", date.Value.Date);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one order added...");
                    DisplayOrders();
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

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (id.Text == "" || name.Text == "" || phone.Text == "" || location.Text == ""
                    || date.Value == null || size.Text == "" || filling.Text == "" || cover.Text == ""
                    || strata.Text == "" || dough.Text == "" || price.Text == "")
                {
                    MessageBox.Show("Missing information...");
                }
                else
                {
                    con.Open();
                    string query = "update Orders set Id=@id, cu_name=@name,phone_number=@phone," +
                        "location=@lo,date=@date, size=@size, filling=@fil, coverage=@cover," +
                        "strata=@str,dough=@dough,price=@price ";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id.Text);
                    cmd.Parameters.AddWithValue("@name", name.Text);
                    cmd.Parameters.AddWithValue("@phone", Convert.ToInt64(phone.Text));
                    cmd.Parameters.AddWithValue("@lo", location.Text);
                    cmd.Parameters.AddWithValue("@date", date.Value.Date);
                    cmd.Parameters.AddWithValue("@size", Convert.ToInt32(size.Text));
                    cmd.Parameters.AddWithValue("@fil", filling.Text);
                    cmd.Parameters.AddWithValue("@cover", cover.Text);
                    cmd.Parameters.AddWithValue("@str",Convert.ToInt32(strata.Text));
                    cmd.Parameters.AddWithValue("@dough", dough.Text);
                    cmd.Parameters.AddWithValue("@phone", Convert.ToDecimal(price.Text));

                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one order updated...");
                    DisplayOrders();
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

        private void DelBtn_Click(object sender, EventArgs e)
        {
            if(id.Text=="")
            {
                MessageBox.Show("Enter customer number");
            }
            try
            {
                if (id.Text == "" || name.Text == "" || phone.Text == "" || location.Text == ""
                    || date.Value == null || size.Text == "" || filling.Text == "" || cover.Text == ""
                    || strata.Text == "" || dough.Text == "" || price.Text == "")
                {
                    MessageBox.Show("Missing information...");
                }
                else
                {
                    con.Open();
                    string query = "delete from Orders where Id=@id";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id",Convert.ToInt32( id.Text));
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one order deleted...");
                    DisplayOrders();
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            id.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            name.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            phone.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            location.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            date.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            size.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
           filling.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            cover.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            strata.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            dough.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
            price.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            id.Text ="";
            name.Text = "";
            phone.Text = "";
            location.Text = "";
            date.Value = DateTime.Now;
            size.Text = "";
            filling.Text = "";
            cover.Text = "";
            strata.Text = "";
            dough.Text = "";
            price.Text = "";
            
        }

        private void id_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void phone_KeyPress(object sender, KeyPressEventArgs e)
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
