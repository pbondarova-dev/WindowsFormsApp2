using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form5 : Form
    {
        Student stude = new Student();
        public Form5(Student stud)
        {
            InitializeComponent();
            this.stude = stud;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
            this.Hide();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            label2.Text = Convert.ToString(stude.ball);
        }
    }
}
