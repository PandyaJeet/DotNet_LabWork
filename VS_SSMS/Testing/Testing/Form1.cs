using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Testing
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=mydb;Integrated Security=True;Trust Server Certificate=True");
        public Form1()
        {
            InitializeComponent();
            //Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=mydb;Integrated Security=True;Trust Server Certificate=True
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                con.Open();
                string name = textBox1.Text;
                string city = textBox2.Text;
                string mobile = textBox3.Text;
                string query = "INSERT INTO STUD (SNAME, SCITY, MOBILE) VALUES ('" + name + "','" + city + "','" + mobile + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Hello, Worlded");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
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
                string query = "SELECT * FROM STUD ";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string name = textBox1.Text;
                string city = textBox2.Text;
                string mobile = textBox3.Text;
                string query = "UPDATE STUD SET SNAME = '" + name + "',SCITY = '" + city + "',MOBILE = '" + mobile + "' WHERE SNAME = '"+name+"'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Hello, Worlded");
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells[1].Value.ToString();
                textBox2.Text = row.Cells[2].Value.ToString();
                textBox3.Text = row.Cells[3].Value.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "DELETE FROM STUD WHERE SNAME = @FIRSTNM";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@firstnm", textBox1.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data deleted successfully");
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
