using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AllInOne
{
    public partial class Form4 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ALLINONE;Integrated Security=True");
        public Form4()
        {
            InitializeComponent();
        }

        private void display()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Book", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                display();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO Book (BookID, BookName, Author, Category, Price) VALUES (@BookID, @BookName, @Author, @Category, @Price)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookID", int.Parse(bid.Text));
                cmd.Parameters.AddWithValue("@BookName", bname.Text);
                cmd.Parameters.AddWithValue("@Author", author.Text);
                cmd.Parameters.AddWithValue("@Category", category.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(price.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Entered Successfully");
                display();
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "UPDATE Book SET BookName = @BookName, Author = @Author, Category = @Category, Price = @Price WHERE BookID = @BookID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookName", bname.Text);
                cmd.Parameters.AddWithValue("@Author", author.Text);
                cmd.Parameters.AddWithValue("@Category", category.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(price.Text));
                cmd.Parameters.AddWithValue("@BookID", int.Parse(bid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                display();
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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "DELETE FROM Book WHERE BookID = @BookID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookID", int.Parse(bid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                bid.Text = "";
                bname.Text = "";
                author.Text = "";
                category.Text = "";
                price.Text = "";
                display();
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

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                display();
                MessageBox.Show("Form Refreshed Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // header click gives -1, the empty last row has no values
            if (e.RowIndex < 0 || dataGridView1.CurrentRow.IsNewRow)
            {
                return;
            }
            bid.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            bname.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            author.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            category.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            price.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
        }
    }
}
