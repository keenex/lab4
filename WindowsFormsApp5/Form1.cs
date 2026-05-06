using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (float.TryParse(textBox1.Text, out float a))
            {
                switch (listBox1.SelectedIndex)
                {
                    case 0:
                        textBox2.Text = Math.Tan(a).ToString();
                        break;
                    case 1:
                        textBox2.Text = Math.Sin(a).ToString(); 
                        break;
                    case 2:
                        textBox2.Text = Math.Log(a).ToString();
                        break;
                }
            }
        }
    }
}
