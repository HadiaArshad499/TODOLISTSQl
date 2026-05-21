using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TODOLISTSQl
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        public string TaskTitle;
        public string TaskDescription;
        private void Form6_Load(object sender, EventArgs e)
        {
            txtTitle.Text = TaskTitle;
            txtDescription.Text = TaskDescription;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {


            Form6 f = new Form6();

            {
                f.TaskTitle = "Buy Books";
                f.TaskDescription = "Buy math and science books from market";

                f.Show();
                Application.Exit();
            }
        }
    }
}