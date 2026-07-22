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
using System.Drawing.Printing;

namespace cakeShop
{
    public partial class bill : Form
    {
        public bill()
        {
            InitializeComponent();
        }
        readonly SqlConnection con = new SqlConnection(
            connectionString: @"Data Source=NUJAIM;Initial Catalog=CAKE;Integrated Security=True");
        private void DisplayBill()
        {
            try
            {
                con.Open();
                string query = "select * from Bill";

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

        private void bill_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cAKEDataSet3.Bill' table. You can move, or remove it, as needed.
            this.billTableAdapter1.Fill(this.cAKEDataSet3.Bill);
            // TODO: This line of code loads data into the 'cAKEDataSet3.Bill' table. You can move, or remove it, as needed.
            this.billTableAdapter1.Fill(this.cAKEDataSet3.Bill);
           

        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            home h = new home();
            h.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //textBox1.Text=Convert.ToString(textBox1.Text);
            //try
            //{
            //    con.Open();
            //    if (!string.IsNullOrEmpty(textBox1.Text))
            //    {
            //        string query = "select product_name,type,addition from Prudocts where Id=@id";
            //        SqlCommand cmd = new SqlCommand(query, con);

            //        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id.Text));
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.Read())
            //        {
            //            pro_name.Text = reader["product_name"].ToString();
            //            describe.Text = reader["type"].ToString() + " " + reader["addicion"].ToString();
            //        }
            //    }
            //    else
            //    {
            //        pro_name.Text = "";
            //        describe.Text = "";
            //    }
                    
            //}

            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    con.Close();
            //}
        }

        private void pro_name_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                if (textBox1.Text!="")
                {
                    string query = "select product_name,type,additions,price from Products where Id=@id";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        pro_name.Text = reader["product_name"].ToString();
                        describe.Text = reader["type"].ToString() + " " + reader["additions"].ToString();
                        price.Text = reader["price"].ToString();
                    }
                }
                else
                {
                    pro_name.Text = "";
                    describe.Text = "";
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

        private void AddBtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (textBox1.Text == "" || pro_name.Text == "" || describe.Text == "" 
                    || quantity.Text == "" || price.Text == "" || dateTimePicker1.Value==null)
                {
                    MessageBox.Show("Missing information...");
                }
                else if(quantity.Text == "0")
                {
                    MessageBox.Show("Cannot write 0 in quantity.");
                }
                else
                {
                    con.Open();
                    string qu = "select quantity from products where id=@id";
                    SqlCommand c = new SqlCommand(qu, con);
                    c.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                    int q = (int)c.ExecuteScalar();
                    if (Convert.ToInt32(quantity.Text) > q)
                    {
                        MessageBox.Show($"quantity is not enugh the \nquantity = {q}");
                        con.Close();
                    }
                    else { 
                    Decimal total = Convert.ToDecimal(price.Text) * Convert.ToInt32(quantity.Text);
                    totals.Text=total.ToString();
                    string query = "insert into Bill values('" +Convert.ToInt32(textBox1.Text) +
                        "','" + pro_name.Text + "','" + describe.Text + "','" + 
                        Convert.ToInt32(quantity.Text) + "','" +
                        Convert.ToDecimal(price.Text) + "','" +
                        total + "',@date)";

                        string query3 = "select max(Id)+1 from Bill";
                        SqlCommand cmd3 = new SqlCommand(query3, con);
                        int bill_num = (int)cmd3.ExecuteScalar();
                        id.Text = bill_num.ToString();

                        string query2 = "update Products set quantity=quantity-@qu";
                        SqlCommand cmd2 = new SqlCommand(query2, con);
                        cmd2.Parameters.AddWithValue("@qu", Convert.ToInt32(quantity.Text));
                        cmd2.ExecuteNonQuery();

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("one bill added...");
                    print();
                    DisplayBill();
                    }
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
                if (id.Text == "" || textBox1.Text == "" || pro_name.Text == "" || describe.Text == ""
                    || quantity.Text == "" || price.Text == "" || totals.Text == "" || dateTimePicker1.Value == null)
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
                    string qu = "select quantity from products where id=@id";
                    SqlCommand c = new SqlCommand(qu, con);
                    c.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                    if (c.ExecuteScalar() == null)
                    {
                        MessageBox.Show("not found this product");
                    }
                    else
                    {
                        int q = (int)c.ExecuteScalar();
                        if (Convert.ToInt32(quantity.Text) > q)
                        {
                            MessageBox.Show($"quantity is not enugh \nthe quantity = {q}");
                            con.Close();
                        }
                        else
                        {
                            //retrive quantity that is in bill and added to quantity in products
                            string qu1 = "select quantity from bill where id=@id";
                            SqlCommand c1 = new SqlCommand(qu1, con);
                            c1.Parameters.AddWithValue("@id", Convert.ToInt32(id.Text));
                            int q1 = (int)c1.ExecuteScalar();
                            int real_quantity = q + q1;
                            //calculate total = price*quantity
                            Decimal total = Convert.ToDecimal(price.Text) * Convert.ToInt32(quantity.Text);
                            totals.Text = total.ToString();
                            //update quantity to be real num
                            string query1 = "update Products set quantity=@qu where Id=@id";
                            SqlCommand cmd1 = new SqlCommand(query1, con);
                            cmd1.Parameters.AddWithValue("@qu", real_quantity);
                            cmd1.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                            cmd1.ExecuteNonQuery();
                           // update bill
                            string query = "update Bill set product_id=@pro_id, name=@name, " +
                                "describtion=@desc, quantity=@qu, price_once=@price,total=@total" +
                                ",date=@date where Id=@id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id.Text));
                            cmd.Parameters.AddWithValue("@pro_id", Convert.ToInt32(textBox1.Text));
                            cmd.Parameters.AddWithValue("@name", pro_name.Text);
                            cmd.Parameters.AddWithValue("@desc", describe.Text);
                            cmd.Parameters.AddWithValue("@qu", Convert.ToInt32(quantity.Text));
                            cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(price.Text));
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                            cmd.ExecuteNonQuery();
                            //upddate quantity product
                            string query2 = "update Products set quantity=quantity-@qu where Id=@id";
                            SqlCommand cmd2 = new SqlCommand(query2, con);
                            cmd2.Parameters.AddWithValue("@qu", Convert.ToInt32(quantity.Text));
                            cmd2.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                            cmd2.ExecuteNonQuery();
                            con.Close();
                            MessageBox.Show("one bill updated...");
                            print();
                            DisplayBill();
                        }
                    }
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
            id.Text= dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            textBox1.Text= dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            pro_name.Text= dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            describe.Text=dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            quantity.Text= dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            price.Text= dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            totals.Text= dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            dateTimePicker1.Text=dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            id.Text = "";
            textBox1.Text = "";
            pro_name.Text = "";
            describe.Text = "";
            quantity.Text = "";
            price.Text = "";
            totals.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }
        private void print()
        {
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDocument;
            previewDialog.PrintPreviewControl.Zoom = 1;
            previewDialog.ShowDialog();
        }
        private void PrintBtn_Click(object sender, EventArgs e)
        {

        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Retrieve the bill information from your database
           
            //string billNumber = textBox1.Text;
            //decimal amount =  Convert.ToDecimal(price.Text);
            //DateTime dueDate =DateTime.Now;

            // Set up the font and brush for drawing
            Font font = new Font("Arial", 12, FontStyle.Regular);
            Brush brush = Brushes.Black;

            // Set up the page layout
            int margin = 50;
            int lineHeight = font.Height + 5;
            int currentY = margin;

            // Draw the bill information on the page
            e.Graphics.DrawString("Date: " + dateTimePicker1.Text, font, brush, margin, currentY);
            currentY += lineHeight;
            e.Graphics.DrawString("Bill Number: " + id.Text, font, brush, margin, currentY);
            currentY += lineHeight; 
            e.Graphics.DrawString("Product Number: " + textBox1.Text, font, brush, margin, currentY);
            currentY += lineHeight; 
            e.Graphics.DrawString("Product Name: " + pro_name.Text, font, brush, margin, currentY);
            currentY += lineHeight;
            e.Graphics.DrawString("Describtion: " + describe.Text, font, brush, margin, currentY);
            currentY += lineHeight;
            e.Graphics.DrawString("Quantity: " + quantity.Text, font, brush, margin, currentY);
            currentY += lineHeight;
            e.Graphics.DrawString("Price: " + price.Text, font, brush, margin, currentY);
            currentY += lineHeight;
            e.Graphics.DrawString("Total: " + totals.Text, font, brush, margin, currentY);
            
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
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

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    con.Open();
                    if (textBox1.Text != "")
                    {
                        string query = "select product_name,type,additions,price from Products where Id=@id";
                        SqlCommand cmd = new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            pro_name.Text = reader["product_name"].ToString();
                            describe.Text = reader["type"].ToString() + " " + reader["additions"].ToString();
                            price.Text = reader["price"].ToString();
                        }
                    }
                    else
                    {
                        pro_name.Text = "";
                        describe.Text = "";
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
    }
}

