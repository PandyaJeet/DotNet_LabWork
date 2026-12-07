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
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ALLINONE;Integrated Security=True");
        public Form3()
        {
            InitializeComponent();
        }

        private void display()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Form3_Load(object sender, EventArgs e)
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
                string query = "INSERT INTO Student (StudentID, Name, Course, Semester, Mobile) VALUES (@StudentID, @Name, @Course, @Semester, @Mobile)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentID", int.Parse(sid.Text));
                cmd.Parameters.AddWithValue("@Name", name.Text);
                cmd.Parameters.AddWithValue("@Course", course.Text);
                cmd.Parameters.AddWithValue("@Semester", int.Parse(semester.Text));
                cmd.Parameters.AddWithValue("@Mobile", mobile.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Entered Successfully");
                display();
            }
            catch (Exception ex)
            {
                // same StudentID twice gives a primary key error here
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
                string query = "UPDATE Student SET Name = @Name, Course = @Course, Semester = @Semester, Mobile = @Mobile WHERE StudentID = @StudentID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name.Text);
                cmd.Parameters.AddWithValue("@Course", course.Text);
                cmd.Parameters.AddWithValue("@Semester", int.Parse(semester.Text));
                cmd.Parameters.AddWithValue("@Mobile", mobile.Text);
                cmd.Parameters.AddWithValue("@StudentID", int.Parse(sid.Text));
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
                string query = "DELETE FROM Student WHERE StudentID = @StudentID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentID", int.Parse(sid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted Successfully");
                sid.Text = "";
                name.Text = "";
                course.Text = "";
                semester.Text = "";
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
            sid.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            course.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            semester.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            mobile.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
        }
    }
}
