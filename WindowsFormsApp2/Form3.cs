using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        Student st = new Student();
        public Form3(Student s)
        {
            InitializeComponent();
            this.st = s;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            st.ball = 0;
            if (checkBox1.Checked == true|| checkBox2.Checked == true
                || checkBox3.Checked == true) st.ball = 1;
            else if (checkBox1.Checked == true && checkBox2.Checked == true 
                && checkBox3.Checked == false|| checkBox1.Checked == true 
                && checkBox2.Checked == false && checkBox3.Checked == true ||
                checkBox1.Checked == false && checkBox2.Checked == true
                && checkBox3.Checked == true) 
                st.ball = 2;
            else if (checkBox1.Checked == true && checkBox2.Checked == true
                && checkBox3.Checked == true) st.ball = 3;
            else st.ball = 0;
            Form4 f = new Form4(st);
            f.ShowDialog();
        }
    }
}
