using Microsoft.Data.SqlClient;
namespace HelloWorldDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=mydb;Integrated Security=True;Trust Server Certificate=True
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=mydb;Integrated Security=True;Trust Server Certificate=True");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
