namespace Area_Rect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int l = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            MessageBox.Show("Area of Rectangle : " + (l*b), "Area of Rectangle");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
