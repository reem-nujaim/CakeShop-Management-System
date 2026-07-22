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
    public partial class product : Form
    {
        public product()
        {
            InitializeComponent();
            DisplayProduct();
        }
        readonly SqlConnection con = new SqlConnection(
            connectionString: @"Data Source=NUJAIM;Initial Catalog=CAKE;Integrated Security=True");

        private void DisplayProduct()
        {
            try
            {
                con.Open();
                string query = "select * from Products";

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
        private void product_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cAKEDataSet.Products' table. You can move, or remove it, as needed.
            this.productsTableAdapter.Fill(this.cAKEDataSet.Products);

        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            home home = new home();
            home.Show();
            this.Close();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (name.Text == "" || type.Text == "" || add.Text == "" || quantity.Text == "" || price.Text == "")
                {
                    MessageBox.Show("Missing information...");
                }
                else if (quantity.Text == "0")
                {
                    MessageBox.Show("Cannot write 0 in quantity.");
                }
                else
                {
                    con.Open();
                    string query = "insert into Products values('" + name.Text +
                        "','" + type.Text + "','" + add.Text + "','" + Convert.ToInt32(quantity.Text) + "','" + Convert.ToDecimal(price.Text) + "')";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one product added...");
                    DisplayProduct();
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
            try
            {
                if (name.Text == "" || type.Text == "" || add.Text == "" || quantity.Text == "" || price.Text == "")
                {
                    MessageBox.Show("Missing information...");
                }
                else
                {
                    con.Open();
                    string query = "delete from Products where Id='" + Convert.ToInt32(num.Text) + "'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one product deleted...");
                    DisplayProduct();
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

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            num.Text = "";
            name.Text = "";
            price.Text = "";
            type.Text = "";
            add.Text = "";
            quantity.Text = "";

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            num.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            name.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            type.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            add.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            quantity.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            price.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (name.Text == "" || type.Text == "" || add.Text == "" || quantity.Text == "" || price.Text == "")
                {
                    MessageBox.Show("Missing information...");
                }
                else if (quantity.Text == "0")
                {
                    MessageBox.Show("Cannot write 0 in quantity.");
                }
                else
                {
                    con.Open();
                    string query = "update Products set product_name=@name, type=@type, additions=@add," +
                        "quantity=@qu, price=@price where Id=@id";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(num.Text));
                    cmd.Parameters.AddWithValue("@name", name.Text);
                    cmd.Parameters.AddWithValue("@type", type.Text);
                    cmd.Parameters.AddWithValue("@add", add.Text);
                    cmd.Parameters.AddWithValue("@qu", Convert.ToInt32(quantity.Text));
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(price.Text));
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one product updated...");
                    DisplayProduct();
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

        private void quantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
            if (!e.Handled && sender is TextBox quantity)
            {
                if (int.TryParse(quantity.Text + e.KeyChar, out int value))
                {
                    if (value > 0)
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                        MessageBox.Show("Cannot write 0 in quantity.");
                    }
                }
            }
        }

    }
}
