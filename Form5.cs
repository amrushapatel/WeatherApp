using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WeatherApp
{
    public partial class Form5 : Form
    { 
        SqlConnection conn;
        public Form5()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDBFilename=""C:\Users\Raj Parmar\source\repos\RAJ\WeatherApp\Properties\Database1.mdf""; 
            Integrated Security = True");
           conn.Open();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string uname, pass, cpass, email;
            uname = textBox1.Text;
            pass = textBox2.Text;
            cpass = textBox3.Text;
            email = textBox4.Text;
            if (string.IsNullOrWhiteSpace(uname))
            {
                MessageBox.Show("Please input Username properly.");
                return;
            }
            if (uname.Contains(" "))
            {
                MessageBox.Show("Cannot contain whitespace");
                return;
            }
            if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Enter proper password");
                return;
            }
            if (pass.Length > 14 || pass.Length < 8)
            {
                MessageBox.Show("Password cannot be more than 14 character or less than 8 character");
                return;
            }
            if (!pass.Any(char.IsUpper))
            {
                MessageBox.Show("Must contain atleast one Uppercase in Password");
                return;
            }
            if (!pass.Any(char.IsLower))
            {
                MessageBox.Show("Atleast one character should be Lowercase");
                return;
            }
            else
            {
                String query = "Insert into [Sudtls] (uname , pass , cpasss , email) Values(@uname1 , @pass1 , @cpass1 , @email1);";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uname1", textBox1.Text);
                cmd.Parameters.AddWithValue("@pass1", textBox2.Text);
                cmd.Parameters.AddWithValue("@cpass1", textBox3.Text);
                cmd.Parameters.AddWithValue("@email1", textBox4.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sign Up Successfull");
                Form2 frm = new Form2();
                frm.Show();

            } 
        }
        private void Form5_Load(object sender, EventArgs e)
        {
           
        }
        private void converyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void cityManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void menuStrip1_ItemClicked(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
       
    }
}
