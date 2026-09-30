namespace Dept_Subject_Combobox_Listbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dept = comboBox1.SelectedItem.ToString();
            string subject = listBox1.SelectedItem.ToString();
            MessageBox.Show("Department : " + dept + "\nSubject : " + subject);
        }
    }
}
