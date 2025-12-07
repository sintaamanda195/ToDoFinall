using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class UpdateTaskForm : Form
    {
        QueryToDataBase queryToDataBase = new QueryToDataBase();
        MyTaskForm parentForm;
        int taskId;

        public UpdateTaskForm()
        {
            InitializeComponent();
        }

        public UpdateTaskForm(MyTaskForm parent, int id)
        {
            InitializeComponent();
            parentForm = parent;
            taskId = id;
            CenterToScreen();
        }

        private void UpdateTaskForm_Load(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    TaskName,
                    DueDate,
                    TaskDescription,
                    Priority,
                    IsCompleted
                FROM Tasks
                WHERE TaskId = " + taskId + @"
                  AND UserId = " + AuthorizedUser.Id;

            DataTable table = queryToDataBase.getTable(query);

            if (table.Rows.Count == 1)
            {
                DataRow row = table.Rows[0];

                nameTb.Text = row["TaskName"].ToString();
                
                if (row["DueDate"] != DBNull.Value)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(row["DueDate"]);
                }

                descriptionTb.Text = row["TaskDescription"] == DBNull.Value
                    ? ""
                    : row["TaskDescription"].ToString();

                priorityTb.Text = row["Priority"] == DBNull.Value
                    ? "1"
                    : Convert.ToInt32(row["Priority"]).ToString();

                checkBox1.Checked = row["IsCompleted"] != DBNull.Value &&
                                    Convert.ToBoolean(row["IsCompleted"]);
            }
            else
            {
                MessageBox.Show("Task not found or you don't own it.", "Error");
                Close();
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string taskName = nameTb.Text.Trim();
            string taskDescription = descriptionTb.Text.Trim();
            string priorityText = priorityTb.Text.Trim();
            DateTime dueDate = dateTimePicker1.Value;
            bool isCompleted = checkBox1.Checked;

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

            string taskDescriptionSql = string.IsNullOrEmpty(taskDescription)
                ? "NULL"
                : "N'" + safeTaskDescription + "'";

            int isCompletedInt = isCompleted ? 1 : 0;

            string query = @"
                UPDATE Tasks
                SET 
                    TaskName = N'" + safeTaskName + @"',
                    DueDate = '" + dueDate.ToString("yyyy-MM-dd HH:mm:ss") + @"',
                    TaskDescription = " + taskDescriptionSql + @",
                    Priority = " + priority + @",
                    IsCompleted = " + isCompletedInt + @"
                WHERE TaskId = " + taskId + @"
                  AND UserId = " + AuthorizedUser.Id;

            try
            {
                queryToDataBase.giveQuery(query);

                if (parentForm != null)
                    parentForm.RefreshTasks();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating task:\n" + ex.Message, "Error");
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
    }
}
