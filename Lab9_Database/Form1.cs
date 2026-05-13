using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab9_Database
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=Database.db;Version=3;";
        public Form1()
        {
            InitializeComponent();
            CreateTable();

        }

        private void CreateTable()
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = @"
                CREATE TABLE IF NOT EXISTS Applications (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Field1 TEXT,
                    Field2 TEXT,
                    Field3 TEXT,
                    Field4 TEXT,
                    Field5 TEXT,
                    Field6 TEXT,
                    Field7 TEXT,
                    Field8 TEXT,
                    Field9 TEXT,
                    Field10 TEXT,
                    Field11 TEXT,
                    Field12 TEXT,
                    Field13 TEXT,
                    Field14 TEXT,
                    Field15 TEXT
                )";

                SQLiteCommand command = new SQLiteCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = @"
                INSERT INTO Applications (
                    Field1, Field2, Field3, Field4, Field5,
                    Field6, Field7, Field8, Field9, Field10,
                    Field11, Field12, Field13, Field14, Field15
                )
                VALUES (
                    @f1, @f2, @f3, @f4, @f5,
                    @f6, @f7, @f8, @f9, @f10,
                    @f11, @f12, @f13, @f14, @f15
                )";

                SQLiteCommand command = new SQLiteCommand(query, connection);

                command.Parameters.AddWithValue("@f1", textBox1.Text);
                command.Parameters.AddWithValue("@f2", textBox2.Text);
                command.Parameters.AddWithValue("@f3", textBox3.Text);
                command.Parameters.AddWithValue("@f4", textBox4.Text);
                command.Parameters.AddWithValue("@f5", textBox5.Text);
                command.Parameters.AddWithValue("@f6", textBox6.Text);
                command.Parameters.AddWithValue("@f7", textBox7.Text);
                command.Parameters.AddWithValue("@f8", textBox8.Text);
                command.Parameters.AddWithValue("@f9", textBox9.Text);
                command.Parameters.AddWithValue("@f10", textBox10.Text);
                command.Parameters.AddWithValue("@f11", textBox11.Text);
                command.Parameters.AddWithValue("@f12", textBox12.Text);
                command.Parameters.AddWithValue("@f13", textBox13.Text);
                command.Parameters.AddWithValue("@f14", textBox14.Text);
                command.Parameters.AddWithValue("@f15", textBox15.Text);

                command.ExecuteNonQuery();

                MessageBox.Show("Dane zostały zapisane");
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Applications";

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
