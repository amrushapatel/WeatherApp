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



namespace WeatherApp
{
    public partial class Form3 : Form
    {
        SqlConnection conn;
        public Form3()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDBFilename=""C:\Users\Raj Parmar\source\repos\RAJ\WeatherApp\Properties\Database1.mdf""; 
            Integrated Security=True");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            String query = "select * from [CityWeather]";
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String checkQuery = "SELECT COUNT(*) FROM [CityWeather] WHERE Id = @Id";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@Id", textBox1.Text);

            conn.Open();
            int count = (int)checkCmd.ExecuteScalar();
            conn.Close();

            if (count > 0)
            {
                MessageBox.Show("Id already exists. Please use a unique Id.");
            }
            else
            {
                String query = "INSERT INTO [CityWeather] (Id, Date, Country, avg_temp, avg_humidity, avg_winds_kmh, avg_weather) " +
                               "VALUES (@Id, @Date, @Country, @avg_temp, @avg_humidity, @avg_winds_kmh, @avg_weather)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", textBox2.Text);
                cmd.Parameters.AddWithValue("@Country", textBox3.Text);
                cmd.Parameters.AddWithValue("@avg_temp", textBox4.Text);
                cmd.Parameters.AddWithValue("@avg_humidity", textBox5.Text);
                cmd.Parameters.AddWithValue("@avg_winds_kmh", textBox6.Text);
                cmd.Parameters.AddWithValue("@avg_weather", textBox7.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM [CityWeather]", conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                MessageBox.Show("Saved");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string Id = selectedRow.Cells["Id"].Value.ToString();
                string newDate = selectedRow.Cells["Date"].Value.ToString();
                string newCountry = selectedRow.Cells["Country"].Value.ToString();
                string newAvgTemp = selectedRow.Cells["avg_temp"].Value.ToString();
                string newAvgHumidity = selectedRow.Cells["avg_humidity"].Value.ToString();
                string newAvgWinds = selectedRow.Cells["avg_winds_kmh"].Value.ToString();
                string newAvgWeather = selectedRow.Cells["avg_weather"].Value.ToString();
                string query = "UPDATE [CityWeather] SET Date = @Date, Country = @Country, avg_temp = @avg_temp, avg_humidity = @avg_humidity, avg_winds_kmh = @avg_winds_kmh, avg_weather = @avg_weather WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@Date", newDate);
                cmd.Parameters.AddWithValue("@Country", newCountry);
                cmd.Parameters.AddWithValue("@avg_temp", newAvgTemp);
                cmd.Parameters.AddWithValue("@avg_humidity", newAvgHumidity);
                cmd.Parameters.AddWithValue("@avg_winds_kmh", newAvgWinds);
                cmd.Parameters.AddWithValue("@avg_weather", newAvgWeather);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM [CityWeather]", conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                MessageBox.Show("Row updated successfully.");
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selected = dataGridView1.SelectedRows[0];
                String Id = selected.Cells[0].Value.ToString();
                String query = "DELETE FROM [CityWeather] WHERE Id = @Id;";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM [CityWeather]", conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                MessageBox.Show("Deleted");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        private void cityManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void weatherDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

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

        private void weatherForecaastImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.ShowDialog();
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
