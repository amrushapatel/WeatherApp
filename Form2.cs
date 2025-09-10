using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;

namespace WeatherApp
{
    public partial class Form2 : Form
    {
        SqlConnection conn;
        public Form2()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDBFilename=""C:\Users\Raj Parmar\source\repos\RAJ\WeatherApp\Properties\Database1.mdf""; 
            Integrated Security=True");
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                textBox1.Text = ("27°C");
                textBox2.Text = ("60%");
                textBox3.Text = ("10 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Safe to go out, but for safer side wear sunglasses.");
               
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                textBox1.Text = ("25°C");
                textBox2.Text = ("55%");
                textBox3.Text = ("20 km/h");
                textBox4.Text = ("Moderately cloud");
                richTextBox1.Text = ("Safe to go out.");
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                textBox1.Text = ("18°C");
                textBox2.Text = ("88%");
                textBox3.Text = ("22 km/h");
                textBox4.Text = ("Heavy Rain");
                richTextBox1.Text = ("Avoid going out Due to heavy rain.");
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Text = ("29°C");
                textBox2.Text = ("40%");
                textBox3.Text = ("8 km/h");
                textBox4.Text = ("Sunny");
                richTextBox1.Text = ("Cover yourself from sun burn.");

            }
            else if (comboBox1.SelectedIndex == 4)
            {
                textBox1.Text = ("32°C");
                textBox2.Text = ("65%");
                textBox3.Text = ("5 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Excessive heat. Take sunglass or cover your face");
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                textBox1.Text = ("32°C");
                textBox2.Text = ("62%");
                textBox3.Text = ("10 km/h");
                textBox4.Text = ("Partly or moderate cloud");
                richTextBox1.Text = ("Safe to go out, but for safer side wear sunglasses.");
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                textBox1.Text = ("28°C");
                textBox2.Text = ("86%");
                textBox3.Text = ("11 km/h");
                textBox4.Text = ("Mostly cloud");
                richTextBox1.Text = ("Safe to go out");
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                textBox1.Text = ("34°C");
                textBox2.Text = ("64%");
                textBox3.Text = ("3 km/h");
                textBox4.Text = ("Excessive heat");
                richTextBox1.Text = ("Cover yourself for protecting your health and skin.");
            }
            else if (comboBox1.SelectedIndex == 8)
            {
                textBox1.Text = ("19°C");
                textBox2.Text = ("64%");
                textBox3.Text = ("8 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Safe to go out.");
            }
            else if (comboBox1.SelectedIndex == 9)
            {
                textBox1.Text = ("31°C");
                textBox2.Text = ("62%");
                textBox3.Text = ("10 km/h");
                textBox4.Text = ("Haze");
                richTextBox1.Text = ("Safe to go out.");
            }
            else if (comboBox1.SelectedIndex == 10)
            {
                textBox1.Text = ("31°C");
                textBox2.Text = ("70%");
                textBox3.Text = ("23 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Good air prefer to go out.");

            }
            else if (comboBox1.SelectedIndex == 11)
            {
                textBox1.Text = ("28°C");
                textBox2.Text = ("61%");
                textBox3.Text = ("11 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Safe to go out.");
            }
            else if (comboBox1.SelectedIndex == 12)
            {
                textBox1.Text = ("31°C");
                textBox2.Text = ("69%");
                textBox3.Text = ("0 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Not good air available prefer to stay home.");
            }
            else if (comboBox1.SelectedIndex == 13)
            {
                textBox1.Text = ("31°C");
                textBox2.Text = ("69%");
                textBox3.Text = ("8 km/h");
                textBox4.Text = ("Partly or moderately cloud");
                richTextBox1.Text = ("Safe to go out, but for safer side wear sunglasses.");
            }
            else if (comboBox1.SelectedIndex == 14)
            {
                textBox1.Text = ("34°C");
                textBox2.Text = ("58%");
                textBox3.Text = ("5 km/h");
                textBox4.Text = ("Partly cloud, Haze");
                richTextBox1.Text = ("Safe to stay home.");
            }
            else if (comboBox1.SelectedIndex == 15)
            {
                textBox1.Text = ("35°C");
                textBox2.Text = ("53%");
                textBox3.Text = ("6 km/h");
                textBox4.Text = ("Sunny");
                richTextBox1.Text = ("Fresh sunny day. prefer to take sunlight for 15 min.");
            }
            else if (comboBox1.SelectedIndex == 16)
            {
                textBox1.Text = ("33°C");
                textBox2.Text = ("58%");
                textBox3.Text = ("6 km/h");
                textBox4.Text = ("Hazy, Cloud");
                richTextBox1.Text = ("Safe to go out. Drink water in 1/2 hour.");
            }
            else if (comboBox1.SelectedIndex == 17)
            {
                textBox1.Text = ("33°C");
                textBox2.Text = ("61%");
                textBox3.Text = ("3 km/h");
                textBox4.Text = ("Excessive heat");
                richTextBox1.Text = ("Excessive heat may cause Dizziness. Drink water in few mins");
            }
            else if (comboBox1.SelectedIndex == 18)
            {
                textBox1.Text = ("35°C");
                textBox2.Text = ("61%");
                textBox3.Text = ("14 km/h");
                textBox4.Text = ("Partly cloud");
                richTextBox1.Text = ("Safe to go out, but for safer side wear sunglasses.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            String query = "select * from [CityWeather]";
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(query,conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }
        private void weatherDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void cityManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.ShowDialog();
        }
        private void converyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 frm = new Form4();
            frm.Show();
        }

        private void loginDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.ShowDialog();
        }

        private void weatherForecastImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.ShowDialog();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
