namespace MultipleLanguage_CheckBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str = "";
            if (checkBox1.Checked)
                str += checkBox1.Text + "\n";
            if (checkBox2.Checked)
                str += checkBox2.Text + "\n";
            if (checkBox3.Checked)
                str += checkBox3.Text + "\n";
            if (checkBox4.Checked)
                str += checkBox4.Text + "\n";
            MessageBox.Show(str,"Selected Languages");
        }
    }
}
