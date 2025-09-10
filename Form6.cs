using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace WeatherApp
{
    public partial class Form6 : Form
    {
        SqlConnection conn;
        public Form6()
        { 
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDBFilename=""C:\Users\Raj Parmar\source\repos\RAJ\WeatherApp\Properties\Database1.mdf""; 
            Integrated Security=True");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Add("Andhra Pradesh");
            treeView1.Nodes[0].Nodes.Add("Current Weather");
            treeView1.Nodes[0].Nodes[0].Nodes.Add("Temperature: 27°C, Humidity: 60%, Wind: 10 km/h");
            treeView1.Nodes[0].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 1: Sunny, High: 28°C, Low: 18°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 2: Cloudy, High: 24°C, Low: 16°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 3: Rainy, High: 22°C, Low: 17°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 26°C, Low: 19°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 5: Partly Cloudy, High: 25°C, Low: 17°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 6: Sunny, High: 30°C, Low: 20°C");
            treeView1.Nodes[0].Nodes[1].Nodes.Add("Day 7: Windy, High: 27°C, Low: 18°C");
            treeView1.Nodes.Add("Arunachal Pradesh");
            treeView1.Nodes[1].Nodes.Add("Current Weather");
            treeView1.Nodes[1].Nodes[0].Nodes.Add("Temperature: 22°C, Humidity: 70%, Wind: 5 km/h");
            treeView1.Nodes[1].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 24°C, Low: 16°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 2: Rainy, High: 22°C, Low: 18°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 3: Sunny, High: 26°C, Low: 17°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 25°C, Low: 19°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 5: Cloudy, High: 23°C, Low: 16°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 6: Windy, High: 26°C, Low: 18°C");
            treeView1.Nodes[1].Nodes[1].Nodes.Add("Day 7: Rainy, High: 21°C, Low: 15°C");
            treeView1.Nodes.Add("Assam");
            treeView1.Nodes[2].Nodes.Add("Current Weather");
            treeView1.Nodes[2].Nodes[0].Nodes.Add("Temperature: 26°C, Humidity: 65%, Wind: 8 km/h");
            treeView1.Nodes[2].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 1: Sunny, High: 27°C, Low: 19°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 2: Partly Cloudy, High: 26°C, Low: 18°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 3: Rainy, High: 24°C, Low: 17°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 25°C, Low: 18°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 5: Cloudy, High: 23°C, Low: 16°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 6: Windy, High: 27°C, Low: 19°C");
            treeView1.Nodes[2].Nodes[1].Nodes.Add("Day 7: Sunny, High: 29°C, Low: 20°C");
            treeView1.Nodes.Add("Bihar");
            treeView1.Nodes[3].Nodes.Add("Current Weather");
            treeView1.Nodes[3].Nodes[0].Nodes.Add("Temperature: 30°C, Humidity: 55%, Wind: 12 km/h");
            treeView1.Nodes[3].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 1: Partly Cloudy, High: 31°C, Low: 22°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 2: Sunny, High: 33°C, Low: 23°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 3: Rainy, High: 29°C, Low: 21°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 4: Cloudy, High: 28°C, Low: 20°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 5: Thunderstorm, High: 27°C, Low: 19°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 6: Sunny, High: 32°C, Low: 22°C");
            treeView1.Nodes[3].Nodes[1].Nodes.Add("Day 7: Windy, High: 30°C, Low: 21°C");
            treeView1.Nodes.Add("Chhattisgarh");
            treeView1.Nodes[4].Nodes.Add("Current Weather");
            treeView1.Nodes[4].Nodes[0].Nodes.Add("Temperature: 28°C, Humidity: 58%, Wind: 9 km/h");
            treeView1.Nodes[4].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 29°C, Low: 20°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 2: Partly Cloudy, High: 30°C, Low: 21°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 3: Rainy, High: 28°C, Low: 19°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 27°C, Low: 18°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 5: Sunny, High: 32°C, Low: 22°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 6: Windy, High: 29°C, Low: 21°C");
            treeView1.Nodes[4].Nodes[1].Nodes.Add("Day 7: Cloudy, High: 28°C, Low: 20°C");
            treeView1.Nodes.Add("Gujarat");
            treeView1.Nodes[5].Nodes.Add("Current Weather");
            treeView1.Nodes[5].Nodes[0].Nodes.Add("Temperature: 32°C, Humidity: 45%, Wind: 10 km/h");
            treeView1.Nodes[5].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 1: Sunny, High: 34°C, Low: 22°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 2: Windy, High: 33°C, Low: 23°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 3: Cloudy, High: 32°C, Low: 22°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 4: Rainy, High: 31°C, Low: 21°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 5: Thunderstorm, High: 30°C, Low: 20°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 6: Sunny, High: 34°C, Low: 22°C");
            treeView1.Nodes[5].Nodes[1].Nodes.Add("Day 7: Windy, High: 33°C, Low: 23°C");
            treeView1.Nodes.Add("Goa");
            treeView1.Nodes[6].Nodes.Add("Current Weather");
            treeView1.Nodes[6].Nodes[0].Nodes.Add("Temperature: 29°C, Humidity: 70%, Wind: 5 km/h");
            treeView1.Nodes[6].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 1: Sunny, High: 30°C, Low: 21°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 2: Cloudy, High: 29°C, Low: 22°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 3: Rainy, High: 28°C, Low: 21°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 27°C, Low: 20°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 5: Windy, High: 29°C, Low: 21°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 6: Sunny, High: 30°C, Low: 22°C");
            treeView1.Nodes[6].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 31°C, Low: 23°C");
            treeView1.Nodes.Add("Haryana");
            treeView1.Nodes[7].Nodes.Add("Current Weather");
            treeView1.Nodes[7].Nodes[0].Nodes.Add("Temperature: 31°C, Humidity: 55%, Wind: 12 km/h");
            treeView1.Nodes[7].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 1: Sunny, High: 32°C, Low: 22°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 2: Windy, High: 33°C, Low: 23°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 3: Cloudy, High: 31°C, Low: 21°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 4: Rainy, High: 30°C, Low: 20°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 5: Thunderstorm, High: 29°C, Low: 19°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 6: Sunny, High: 33°C, Low: 23°C");
            treeView1.Nodes[7].Nodes[1].Nodes.Add("Day 7: Windy, High: 32°C, Low: 22°C");
            treeView1.Nodes.Add("Jammu & Kashmir");
            treeView1.Nodes[8].Nodes.Add("Current Weather");
            treeView1.Nodes[8].Nodes[0].Nodes.Add("Temperature: 20°C, Humidity: 60%, Wind: 8 km/h");
            treeView1.Nodes[8].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 21°C, Low: 12°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 2: Rainy, High: 20°C, Low: 13°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 3: Sunny, High: 22°C, Low: 14°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 23°C, Low: 15°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 5: Windy, High: 24°C, Low: 16°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 6: Partly Cloudy, High: 25°C, Low: 17°C");
            treeView1.Nodes[8].Nodes[1].Nodes.Add("Day 7: Rainy, High: 22°C, Low: 14°C");
            treeView1.Nodes.Add("Jharkhand");
            treeView1.Nodes[9].Nodes.Add("Current Weather");
            treeView1.Nodes[9].Nodes[0].Nodes.Add("Temperature: 27°C, Humidity: 65%, Wind: 10 km/h");
            treeView1.Nodes[9].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 1: Sunny, High: 28°C, Low: 19°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 2: Cloudy, High: 27°C, Low: 18°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 3: Rainy, High: 26°C, Low: 20°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 25°C, Low: 19°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 5: Windy, High: 28°C, Low: 21°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 6: Sunny, High: 29°C, Low: 22°C");
            treeView1.Nodes[9].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 30°C, Low: 23°C");
            treeView1.Nodes.Add("Kerala");
            treeView1.Nodes[10].Nodes.Add("Current Weather");
            treeView1.Nodes[10].Nodes[0].Nodes.Add("Temperature: 25°C, Humidity: 75%, Wind: 7 km/h");
            treeView1.Nodes[10].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 26°C, Low: 18°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 2: Rainy, High: 25°C, Low: 19°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 3: Thunderstorm, High: 27°C, Low: 21°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 4: Windy, High: 28°C, Low: 22°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 5: Sunny, High: 30°C, Low: 23°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 6: Cloudy, High: 29°C, Low: 22°C");
            treeView1.Nodes[10].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 31°C, Low: 24°C");
            treeView1.Nodes.Add("Karnataka");
            treeView1.Nodes[11].Nodes.Add("Current Weather");
            treeView1.Nodes[11].Nodes[0].Nodes.Add("Temperature: 28°C, Humidity: 65%, Wind: 9 km/h");
            treeView1.Nodes[11].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 1: Partly Cloudy, High: 29°C, Low: 19°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 2: Sunny, High: 31°C, Low: 20°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 3: Cloudy, High: 28°C, Low: 18°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 4: Rainy, High: 27°C, Low: 17°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 5: Thunderstorm, High: 30°C, Low: 21°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 6: Windy, High: 31°C, Low: 22°C");
            treeView1.Nodes[11].Nodes[1].Nodes.Add("Day 7: Sunny, High: 32°C, Low: 23°C");
            treeView1.Nodes.Add("Maharashtra");
            treeView1.Nodes[12].Nodes.Add("Current Weather");
            treeView1.Nodes[12].Nodes[0].Nodes.Add("Temperature: 29°C, Humidity: 60%, Wind: 10 km/h");
            treeView1.Nodes[12].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 30°C, Low: 21°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 2: Sunny, High: 31°C, Low: 22°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 3: Rainy, High: 28°C, Low: 20°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 27°C, Low: 19°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 5: Partly Cloudy, High: 29°C, Low: 21°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 6: Windy, High: 32°C, Low: 23°C");
            treeView1.Nodes[12].Nodes[1].Nodes.Add("Day 7: Sunny, High: 33°C, Low: 24°C");
            treeView1.Nodes.Add("Madhya Pradesh");
            treeView1.Nodes[13].Nodes.Add("Current Weather");
            treeView1.Nodes[13].Nodes[0].Nodes.Add("Temperature: 27°C, Humidity: 65%, Wind: 8 km/h");
            treeView1.Nodes[13].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 28°C, Low: 19°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 2: Partly Cloudy, High: 29°C, Low: 20°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 3: Rainy, High: 27°C, Low: 18°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 26°C, Low: 17°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 5: Windy, High: 30°C, Low: 21°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 6: Sunny, High: 31°C, Low: 22°C");
            treeView1.Nodes[13].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 32°C, Low: 23°C");
            treeView1.Nodes.Add("Punjab");
            treeView1.Nodes[14].Nodes.Add("Current Weather");
            treeView1.Nodes[14].Nodes[0].Nodes.Add("Temperature: 30°C, Humidity: 55%, Wind: 10 km/h");
            treeView1.Nodes[14].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 1: Sunny, High: 31°C, Low: 22°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 2: Cloudy, High: 29°C, Low: 21°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 3: Rainy, High: 28°C, Low: 20°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 27°C, Low: 19°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 5: Windy, High: 29°C, Low: 21°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 6: Sunny, High: 30°C, Low: 22°C");
            treeView1.Nodes[14].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 32°C, Low: 23°C");
            treeView1.Nodes.Add("Rajasthan");
            treeView1.Nodes[15].Nodes.Add("Current Weather");
            treeView1.Nodes[15].Nodes[0].Nodes.Add("Temperature: 35°C, Humidity: 40%, Wind: 15 km/h");
            treeView1.Nodes[15].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 1: Sunny, High: 37°C, Low: 25°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 2: Partly Cloudy, High: 36°C, Low: 24°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 3: Windy, High: 38°C, Low: 26°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 34°C, Low: 23°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 5: Rainy, High: 33°C, Low: 22°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 6: Sunny, High: 39°C, Low: 27°C");
            treeView1.Nodes[15].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 36°C, Low: 24°C");
            treeView1.Nodes.Add("Uttar Pradesh");
            treeView1.Nodes[16].Nodes.Add("Current Weather");
            treeView1.Nodes[16].Nodes[0].Nodes.Add("Temperature: 32°C, Humidity: 50%, Wind: 12 km/h");
            treeView1.Nodes[16].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 1: Sunny, High: 33°C, Low: 23°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 2: Cloudy, High: 32°C, Low: 22°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 3: Rainy, High: 31°C, Low: 21°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 4: Thunderstorm, High: 30°C, Low: 20°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 5: Windy, High: 34°C, Low: 24°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 6: Sunny, High: 35°C, Low: 25°C");
            treeView1.Nodes[16].Nodes[1].Nodes.Add("Day 7: Partly Cloudy, High: 33°C, Low: 23°C");
            treeView1.Nodes.Add("West Bengal");
            treeView1.Nodes[17].Nodes.Add("Current Weather");
            treeView1.Nodes[17].Nodes[0].Nodes.Add("Temperature: 29°C, Humidity: 70%, Wind: 8 km/h");
            treeView1.Nodes[17].Nodes.Add("7-Day Forecast");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 1: Cloudy, High: 30°C, Low: 22°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 2: Rainy, High: 29°C, Low: 21°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 3: Thunderstorm, High: 28°C, Low: 20°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 4: Windy, High: 31°C, Low: 23°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 5: Partly Cloudy, High: 30°C, Low: 22°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 6: Sunny, High: 32°C, Low: 24°C");
            treeView1.Nodes[17].Nodes[1].Nodes.Add("Day 7: Cloudy, High: 29°C, Low: 21°C");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String query = "select * from [CityWeather]";
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void converyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.ShowDialog();
        }

        private void cityManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }

        private void weatherDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }
        private void weatherForecastImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.ShowDialog();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }
    }
}
