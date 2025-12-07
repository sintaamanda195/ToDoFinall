using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class TaskForm : Form
    {
        private readonly int _taskId;
        private readonly QueryToDataBase _queryToDataBase = new QueryToDataBase();

        public TaskForm()
        {
            InitializeComponent();
        }

        public TaskForm(int taskId)
        {
            InitializeComponent();
            _taskId = taskId;
        }

        private void TaskForm_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            LoadTask();
        }

        private void LoadTask()
        {
            if (_taskId <= 0)
            {
                MessageBox.Show("Invalid task ID.", "Error");
                Close();
                return;
            }

            string query = @"
                SELECT 
                    t.TaskName,
                    t.DueDate,
                    t.TaskDescription,
                    t.Priority,
                    t.IsCompleted,
                    u.FullName
                FROM Tasks t
                LEFT JOIN Users u ON t.UserId = u.UserId
                WHERE t.TaskId = " + _taskId;

            try
            {
                DataTable table = _queryToDataBase.getTable(query);

                if (table.Rows.Count != 1)
                {
                    MessageBox.Show("Task not found.", "Error");
                    Close();
                    return;
                }

                DataRow row = table.Rows[0];

                string taskName = row["TaskName"]?.ToString() ?? "";
                string fullName = row["FullName"] == DBNull.Value ? "Unknown" : row["FullName"].ToString();

                DateTime dueDate = row["DueDate"] == DBNull.Value
                    ? DateTime.Now
                    : Convert.ToDateTime(row["DueDate"]);

                int priority = row["Priority"] == DBNull.Value
                    ? 1
                    : Convert.ToInt32(row["Priority"]);

                bool isCompleted = row["IsCompleted"] != DBNull.Value && Convert.ToBoolean(row["IsCompleted"]);

                string taskDescription = row["TaskDescription"] == DBNull.Value
                    ? ""
                    : row["TaskDescription"].ToString();

                // Title
                label3.Text = taskName;

                // Info
                StringBuilder info = new StringBuilder();
                info.AppendLine("Author: " + fullName);
                info.AppendLine("Due Date: " + dueDate.ToString("yyyy-MM-dd HH:mm"));
                info.AppendLine("Priority: " + priority);
                info.AppendLine("Status: " + (isCompleted ? "Completed" : "Not Completed"));
                if (!string.IsNullOrWhiteSpace(taskDescription))
                    info.AppendLine("Description: " + taskDescription);

                label1.Text = info.ToString().TrimEnd();

                // Description details
                richTextBox1.Text = taskDescription;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading task:\n" + ex.Message, "Error");
                Close();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Form1 newForm = new Form1();
                newForm.Show();
            }
            catch
            {
            }

            Close();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
