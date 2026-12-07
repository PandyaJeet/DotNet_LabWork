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
    public partial class Form2 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ALLINONE;Integrated Security=True");
        int id = 0;
        public Form2()
        {
            InitializeComponent();
        }

        private void display()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Person", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Form2_Load(object sender, EventArgs e)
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
                string query = "INSERT INTO Person (Name, City, Mobile) VALUES (@Name, @City, @Mobile)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name.Text);
                cmd.Parameters.AddWithValue("@City", city.Text);
                cmd.Parameters.AddWithValue("@Mobile", mobile.Text);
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
            if (id == 0)
            {
                MessageBox.Show("Select a row first");
                return;
            }
            try
            {
                con.Open();
                string query = "UPDATE Person SET Name = @Name, City = @City, Mobile = @Mobile WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name.Text);
                cmd.Parameters.AddWithValue("@City", city.Text);
                cmd.Parameters.AddWithValue("@Mobile", mobile.Text);
                cmd.Parameters.AddWithValue("@Id", id);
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
            if (id == 0)
            {
                MessageBox.Show("Select a row first");
                return;
            }
            try
            {
                con.Open();
                string query = "DELETE FROM Person WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                id = 0;
                name.Text = "";
                city.Text = "";
                mobile.Text = "";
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
            id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            city.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            mobile.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
        }
    }
}
