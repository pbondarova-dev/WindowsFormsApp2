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
    public partial class Form4 : Form
    {
        Student stud = new Student();
        public Form4(Student st)
        {
            InitializeComponent();
            this.stud = st;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true) stud.ball += 1;
            Form5 f = new Form5(stud);
            f.ShowDialog();
            this.Hide();
        }
    }
}
