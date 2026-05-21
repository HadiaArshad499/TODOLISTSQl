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
    public partial class Form3 : Form
    {
        public static System.Collections.Generic.List<string> TaskList = new System.Collections.Generic.List<string>();
        public static System.Collections.Generic.List<string> CompletedTasks =
           new System.Collections.Generic.List<string>();
        public Form3()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtTitle.Focus();
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || txtDescription.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            try
            {
                DatabaseHelper db = new DatabaseHelper();

                using (var con = db.GetConnection())
                {
                    con.Open();

                    string query = "INSERT INTO Tasks (Title, Description) VALUES (@t, @d)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                        cmd.Parameters.AddWithValue("@d", txtDescription.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Task Saved Successfully");

                txtTitle.Clear();
                txtDescription.Clear();
                txtTitle.Focus();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}