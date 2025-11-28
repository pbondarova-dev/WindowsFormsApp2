using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            LoadStudents();
        }
        public Student[] student = new Student[50];
        int n;
        private void LoadStudents()
        {
            using (StreamReader reader = new StreamReader("out.txt"))
            {
                n = 0;
                string line;
                line = reader.ReadLine();//считываем строку из файла
                while (line != null)
                {
                    student[n] = new Student();
                    student[n].name = line;
                    line = reader.ReadLine();
                    student[n].ball = Convert.ToInt32(line);
                    line = reader.ReadLine();
                    student[n].day = Convert.ToDateTime(line);
                    line = reader.ReadLine();
                    dataGridView1.Rows.Add();
                    dataGridView1.Rows[n].Cells[0].Value = student[n].name;
                    dataGridView1.Rows[n].Cells[1].Value = student[n].ball;
                    dataGridView1.Rows[n].Cells[2].Value = student[n].day.ToShortDateString();
                    n++;
                }
            }
        }
    }
}
