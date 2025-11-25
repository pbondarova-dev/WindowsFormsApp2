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
            //включаем поток данных для записи в файл
            using (StreamWriter writer = new StreamWriter("out.txt", true))
            {
                //запись в файл
                writer.WriteLine(stude.name);
                writer.WriteLine(Convert.ToString(stude.ball));
                writer.WriteLine(Convert.ToString(stude.day));
                writer.WriteLine();
                writer.Close();
            }
            Application.Exit();// закрыть приложение и все окна выгрузить
            this.Hide();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            label2.Text = Convert.ToString(stude.ball);
        }
    }
}
