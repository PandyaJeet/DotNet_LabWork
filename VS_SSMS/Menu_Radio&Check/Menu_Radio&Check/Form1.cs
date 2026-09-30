namespace Menu_Radio_Check
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str1="";
            string str2 = "";
            if (radioButton1.Checked)
                str1 += radioButton1.Text + "\n";
            else if (radioButton2.Checked)
                str1 += radioButton2.Text + "\n";
            if(checkBox1.Checked)
                str2 += checkBox1.Text + "\n";
            if (checkBox2.Checked)
                str2 += checkBox2.Text + "\n";
            if (checkBox3.Checked)
                str2 += checkBox3.Text + "\n";
            MessageBox.Show(str1 + str2,"Food Preferences");

        }
    }
}
