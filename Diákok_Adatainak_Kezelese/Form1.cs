using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using MySql.Data.MySqlClient;


namespace Diákok_Adatainak_Kezelese
{
    public partial class Form1 : Form
    {
        public List<studentss> students = new List<studentss>();
        public Form1()
        {
            InitializeComponent();
            StreamReader streamReader = new StreamReader("C:\\Users\\kovako775\\Downloads\\Heti_feladat\\Diákok_Adatainak_Kezelese\\students.csv");

            string line = streamReader.ReadLine();
            listBox1.Items.Add(line);
            while (!streamReader.EndOfStream)
            {


                line = streamReader.ReadLine();
                listBox1.Items.Add(line);
                string[] data = line.Split(',');
                int data1 = Int32.Parse(data[0]);
                string data2 = data[1];
                string data3 = data[2];
                int data4 = (int)Convert.ToInt32(data[3]);
                students.Add(new studentss(data1, data2, data3, data4));


            }

        }
        public string connstring = "Server=localhost;Database=students;Uid=root;Pwd=;Port=3307";
        private void button1_Click(object sender, EventArgs e)
        {

            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                conn.Open();
                foreach (studentss item in students)
                {
                    string sql = "INSERT INTO students (id, name, email, age) VALUES (@id, @name, @email, @age)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", item.id);
                    cmd.Parameters.AddWithValue("@name", item.name);
                    cmd.Parameters.AddWithValue("@email", item.email);
                    cmd.Parameters.AddWithValue("@age", item.age);
                    cmd.ExecuteNonQuery();

                }
                conn.Dispose();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM tanulok";
            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                dataGridView1.Rows.Clear();
                dataGridView1.ColumnCount = 4;
                dataGridView1.Columns[0].Name = "ID";
                dataGridView1.Columns[1].Name = "Name";
                dataGridView1.Columns[2].Name = "Email";
                dataGridView1.Columns[3].Name = "Age";
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dataGridView1.Rows.Add(
                        reader.GetInt32("id"),
                        reader.GetString("name"),
                        reader.GetString("email"),
                        reader.GetInt32("age")
                    );
                }
                conn.Dispose();
            }
        }

        public class studentss

        {
            public int id { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public int age { get; set; }
            public studentss(int id, string name, string email, int age)

            {
                this.id = id;
                this.name = name;
                this.email = email;
                this.age = age;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
            textBox1.Text,
            textBox2.Text,
            textBox3.Text,
            textBox4.Text
            );

            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                MySqlCommand cmd = new MySqlCommand("INSERT INTO tanulok (id, name, email, age) VALUES (@id, @name, @email, @age)", conn);
                cmd.Parameters.AddWithValue("@id", textBox1.Text);
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@email", textBox3.Text);
                cmd.Parameters.AddWithValue("@age", textBox4.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Dispose();
            }
        }
    }
}
