using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeatherApp
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double temp))
            {
                if (radioButton1.Checked) 
                {
                    double fahrenheit = (temp * 9 / 5) + 32;
                    textBox2.Text = fahrenheit.ToString("F2"); 
                }
                else if (radioButton2.Checked) 
                {
                    double celsius = (temp - 32) * 5 / 9;
                    textBox2.Text = celsius.ToString("F2"); 
                }
                else
                {
                    MessageBox.Show("Please select a conversion type.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox4.Clear();
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            textBox4.Clear();
        }
        private void weatherDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 weather = new Form2();
            weather.ShowDialog();
        }

        private void cityManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 cityManagement = new Form3();
            cityManagement.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox3.Text, out double temp))
            {
                if (radioButton1.Checked)
                {
                    double fahrenheit = (temp * 9 / 5) + 32;
                    textBox4.Text = fahrenheit.ToString("F2");
                }
                else if (radioButton2.Checked)
                {
                    double celsius = (temp - 32) * 5 / 9;
                    textBox4.Text = celsius.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Please select a conversion type.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        private void loginDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 frm = new Form6();
            frm.ShowDialog();
            
        }
        private void converyToolStripMenuItem_Click(Object sender, EventArgs e)
        {

        }
        private void weatherForecastImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 frm = new Form7();
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
