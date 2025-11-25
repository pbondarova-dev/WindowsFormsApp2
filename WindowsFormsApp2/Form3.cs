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
            bool c1 = checkBox1.Checked;
            bool c2 = checkBox2.Checked;
            bool c3 = checkBox3.Checked;

            if (!c1 && !c2 && !c3)
            {
                st.ball += 0;  // ничего не выбрано
            }
            else if (c1 && !c2 && !c3 || !c1 && c2 && !c3 || !c1 && !c2 && c3)
            {
                st.ball += 1;  // только один вариант
            }
            else if (c1 && c2 && !c3 || c1 && !c2 && c3 || !c1 && c2 && c3)
            {
                st.ball += 2;  // любые два варианта
            }
            else if (c1 && c2 && c3)
            {
                st.ball += 3;  // все три варианта
            }
            Form4 f = new Form4(st);
            f.ShowDialog();
            this.Hide();
        }
    }
}
