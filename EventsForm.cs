using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace lina_ans_najiya_app
{
    public partial class EventsForm : Form
    {
        string dbPath = "EventsDB.sqlite";

        public EventsForm()
        {
            InitializeComponent();
            CreateDatabase();
            LoadEvents();
        }

        // Create SQLite Database and Table
        private void CreateDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var con = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                con.Open();
                string createTableQuery = @"CREATE TABLE IF NOT EXISTS Events (
                                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                EventName TEXT,
                                                Location TEXT,
                                                Date TEXT,
                                                VIP TEXT,
                                                Regular TEXT
                                            );";
                SQLiteCommand cmd = new SQLiteCommand(createTableQuery, con);
                cmd.ExecuteNonQuery();
            }
        }

        // Load events into DataGridView
        private void LoadEvents()
        {
            using (SQLiteConnection con = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                con.Open();
                string selectQuery = "SELECT * FROM Events";
                SQLiteDataAdapter da = new SQLiteDataAdapter(selectQuery, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // Save Button
        private void btnsave_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection con = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                con.Open();
                string insertQuery = "INSERT INTO Events (EventName, Location, Date, VIP, Regular) VALUES (@name, @loc, @date, @vip, @reg)";
                SQLiteCommand cmd = new SQLiteCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@name", txtEventName.Text);
                cmd.Parameters.AddWithValue("@loc", textBox2.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@vip", textBox3.Text);
                cmd.Parameters.AddWithValue("@reg", textBox4.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Event saved successfully!");
            }
            LoadEvents();
            ClearForm();
        }

        // Edit Button
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                using (SQLiteConnection con = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    con.Open();
                    string updateQuery = "UPDATE Events SET EventName=@name, Location=@loc, Date=@date, VIP=@vip, Regular=@reg WHERE Id=@id";
                    SQLiteCommand cmd = new SQLiteCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@name", txtEventName.Text);
                    cmd.Parameters.AddWithValue("@loc", textBox2.Text);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@vip", textBox3.Text);
                    cmd.Parameters.AddWithValue("@reg", textBox4.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Event updated successfully!");
                }
                LoadEvents();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Select an event from the table to edit.");
            }
        }

        // Restart Button (Clear Form)
        private void button3_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Clear form fields
        private void ClearForm()
        {
            txtEventName.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        // When user clicks a row in DataGridView, populate the form for editing
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtEventName.Text = dataGridView1.CurrentRow.Cells["EventName"].Value.ToString();
                textBox2.Text = dataGridView1.CurrentRow.Cells["Location"].Value.ToString();
                dateTimePicker1.Value = DateTime.Parse(dataGridView1.CurrentRow.Cells["Date"].Value.ToString());
                textBox3.Text = dataGridView1.CurrentRow.Cells["VIP"].Value.ToString();
                textBox4.Text = dataGridView1.CurrentRow.Cells["Regular"].Value.ToString();
            }
        }

        // Form Load
        private void EventsForm_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

      
    }
}
