namespace Mouse_Event_Handling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void Form1_Move(object sender, EventArgs e)
        {
            label1.Text = e.X.ToString() + " " + e.Y.ToString();
        }
    }
}
