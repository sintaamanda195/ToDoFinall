using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class AddTaskForm : Form
    {
        QueryToDataBase queryToDataBase = new QueryToDataBase();
        MyTaskForm parentForm;

        public AddTaskForm()
        {
            InitializeComponent();
        }

        public AddTaskForm(MyTaskForm parent)
        {
            InitializeComponent();
            parentForm = parent;
            CenterToScreen();
        }

        private void AddTaskForm_Load(object sender, EventArgs e)
        {
            nameTb.Text = "";
            descriptionTb.Text = "";
            priorityTb.Text = "1";
            checkBox1.Checked = false;
            dateTimePicker1.Value = DateTime.Now.AddDays(1);
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string taskName = nameTb.Text.Trim();
            string taskDescription = descriptionTb.Text.Trim();
            string priorityText = priorityTb.Text.Trim();
            DateTime dueDate = dateTimePicker1.Value;
            bool isCompleted = checkBox1.Checked;

            // Validation
            if (string.IsNullOrWhiteSpace(taskName))
            {
                MessageBox.Show("Enter task name.", "Error");
                return;
            }

            if (!int.TryParse(priorityText, out int priority) || priority < 1 || priority > 5)
            {
                MessageBox.Show("Priority must be a number between 1 and 5.", "Error");
                return;
            }

            // Escape quotes
            string safeTaskName = taskName.Replace("'", "''");
            string safeTaskDescription = taskDescription.Replace("'", "''");

            // Task description can be NULL
            string taskDescriptionSql = string.IsNullOrEmpty(taskDescription)
                ? "NULL"
                : "N'" + safeTaskDescription + "'";

            int isCompletedInt = isCompleted ? 1 : 0;

            string query = @"
                INSERT INTO Tasks (TaskName, DueDate, TaskDescription, Priority, UserId, IsCompleted)
                VALUES (
                    N'" + safeTaskName + @"',
                    '" + dueDate.ToString("yyyy-MM-dd HH:mm:ss") + @"',
                    " + taskDescriptionSql + @",
                    " + priority + @",
                    " + AuthorizedUser.Id + @",
                    " + isCompletedInt + @"
                )";

            try
            {
                queryToDataBase.giveQuery(query);

                if (parentForm != null)
                    parentForm.RefreshTasks();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding task:\n" + ex.Message, "Error");
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Checkbox sets IsCompleted
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
