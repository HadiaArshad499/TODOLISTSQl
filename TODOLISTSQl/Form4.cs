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


namespace TODOLISTSQl
{
    public partial class Form4 : Form
    {
        public static List<string> TaskList = Form3.TaskList;
        public Form4()
        {
            InitializeComponent();
        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {


            DatabaseHelper db = new DatabaseHelper();

            using (var con = db.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Tasks";

                SQLiteDataAdapter da = new SQLiteDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvTasks.DataSource = dt;
            }
        }
    private void btnLoadTasks_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTasks.SelectedRows[0].Cells["Id"].Value);

                DatabaseHelper db = new DatabaseHelper();

                using (var con = db.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM Tasks WHERE Id=@id";

                    SQLiteCommand cmd = new SQLiteCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Task Deleted");

                LoadData();
            }
            else
            {
                MessageBox.Show("Select a task first");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var result = Form3.TaskList
        .Where(x => x.ToLower().Contains(txtSearch.Text.ToLower()))
        .ToList();

            dgvTasks.DataSource = result;
        }
        // COMPLETE BUTTON
        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTasks.SelectedRows[0].Cells["Id"].Value);
                string title = dgvTasks.SelectedRows[0].Cells["Title"].Value.ToString();
                string desc = dgvTasks.SelectedRows[0].Cells["Description"].Value.ToString();

                DatabaseHelper db = new DatabaseHelper();

                using (var con = db.GetConnection())
                {
                    con.Open();

                    // 1. INSERT INTO COMPLETED TABLE
                    string query1 = "INSERT INTO CompletedTasks (Id, Title, Description) VALUES (@id,@t,@d)";
                    SQLiteCommand cmd1 = new SQLiteCommand(query1, con);
                    cmd1.Parameters.AddWithValue("@id", id);
                    cmd1.Parameters.AddWithValue("@t", title);
                    cmd1.Parameters.AddWithValue("@d", desc);
                    cmd1.ExecuteNonQuery();

                    // 2. DELETE FROM MAIN TABLE
                    string query2 = "DELETE FROM Tasks WHERE Id=@id";
                    SQLiteCommand cmd2 = new SQLiteCommand(query2, con);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();
                }

                MessageBox.Show("Task Completed");

                LoadData();
            }
        }
    }
}