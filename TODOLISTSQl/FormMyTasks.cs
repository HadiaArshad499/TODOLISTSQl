using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace TODOLISTSQl
{
    public partial class FormMyTasks : Form
    {
        public FormMyTasks()
        {
            InitializeComponent();
        }
        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void FormMyTasks_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        
    }
}