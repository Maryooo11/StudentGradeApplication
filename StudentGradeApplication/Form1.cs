using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            double english, math, science, filipino, history;
            double average;
            string remarks;

            if (double.TryParse(textBox2.Text, out english) &&
                double.TryParse(textBox3.Text, out math) &&
                double.TryParse(textBox4.Text, out science) &&
                double.TryParse(textBox5.Text, out filipino) &&
                double.TryParse(textBox6.Text, out history))
            {
                average = (english + math + science + filipino + history) / 5;

                if (average >= 75)
                    remarks = "The student passed.";
                else
                    remarks = "The student failed.";

                label8.Text = remarks;
                label9.Text = $"The general average of {textBox1.Text} is {average:F2}.";
            }
            else
            {
                MessageBox.Show("Please enter valid numeric grades.");
            }
        }

    private void GradeResult2_Click(object sender, EventArgs e)
        {

        }
    }
}

