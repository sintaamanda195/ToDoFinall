using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void myRecipeBtn_Click(object sender, EventArgs e)
        {
            MyTaskForm newForm = new MyTaskForm();
            newForm.Show();
            Close();
        }

        private void allRecipeBtn_Click(object sender, EventArgs e)
        {
            AllTaskForm newForm = new AllTaskForm();
            newForm.Show();
            Close();
        }

        private void myHistoriesBtn_Click(object sender, EventArgs e)
        {
            // History feature removed - show message
            MessageBox.Show("Task history feature has been removed.", "Info");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
