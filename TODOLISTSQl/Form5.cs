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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            DatabaseHelper db = new DatabaseHelper();

            using (var con = db.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM CompletedTasks";

                SQLiteDataAdapter da = new SQLiteDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCompleted.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadData();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadData();
        }
       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvCompleted_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }
