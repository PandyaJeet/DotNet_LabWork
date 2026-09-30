using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormConnectivity
{
    public partial class Form2 : Form
    {
        public Form2(string name, string city)
        {
            InitializeComponent();
            label1.Text = name;
            label2.Text = city;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
