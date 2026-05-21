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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
        // ADD BUTTON
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            form.ShowDialog();
        }
        // BUTTON TO OPEN MANAGE FORM
        private void btnManageTasks_Click(object sender, EventArgs e)
        {

            Form4 form = new Form4();
            form.ShowDialog();
        }
        // BUTTON TO OPEN COMPLETE TASKS FORM
        private void btnCompletedTasks_Click(object sender, EventArgs e)
        {
            Form5 form = new Form5();
            form.ShowDialog();
        }
        // BUTTON TO  EXIT FORM
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
