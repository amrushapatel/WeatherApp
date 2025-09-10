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
    public partial class Form7 : Form
    {
        Timer tm;
        private Image[] images;
        private int currentIndex = 0;
        public Form7()
        {
            InitializeComponent();
            tm= new Timer();
            tm.Interval = 1;
            tm.Tick += tm_Tick;
            tm.Start();
            this.Load += new EventHandler(Form7_Load);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://zoom.earth/places/india/");
        }
        private void Form7_Load(object sender, EventArgs e)
        {
            images = new Image[] {
                Image.FromFile("C:\\Users\\Raj Parmar\\Downloads\\weather1.jpg"),
                Image.FromFile("C:\\Users\\Raj Parmar\\Downloads\\weather2.jpg"),
                Image.FromFile("C:\\Users\\Raj Parmar\\Downloads\\weather3.jpg"),
                Image.FromFile("C:\\Users\\Raj Parmar\\Downloads\\weather4.jpg")
            };
        }
        private void button5_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = images[currentIndex];
            currentIndex++;
            if (currentIndex == images.Length)
            {
                currentIndex = 0;
            }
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

        private void converyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 convery = new Form4();
            convery.ShowDialog();
        }

        private void loginDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 login = new Form6();
            login.ShowDialog();
        }

        private void tm_Tick(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("HH:MM:ss");
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Change(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
