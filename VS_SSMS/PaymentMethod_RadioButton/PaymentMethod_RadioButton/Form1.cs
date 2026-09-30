namespace PaymentMethod_RadioButton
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
            if (radioButton1.Checked)
                str += radioButton1.Text + "\n";
            else if (radioButton2.Checked)
                str += radioButton2.Text + "\n";
            else if (radioButton3.Checked)
                str += radioButton3.Text + "\n";
            else if (radioButton4.Checked)
                str += radioButton4.Text + "\n";
            MessageBox.Show("Payment Method Selected : " + str, "Payment Method");
        }
    }
}
