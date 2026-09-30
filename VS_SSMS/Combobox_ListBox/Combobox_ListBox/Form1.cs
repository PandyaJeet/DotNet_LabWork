namespace Combobox_ListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }   

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string greet = comboBox1.SelectedItem.ToString();
            string course = listBox1.SelectedItem.ToString();
            MessageBox.Show(greet + "\nCourse : " + course);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] greet = { "Namaste", "Hello", "Hola" };
            comboBox1.Items.AddRange(greet);
            string[] course = { "Namaste", "Hello", "Hola" };
            listBox1.Items.AddRange(greet);
        }
    }
}
