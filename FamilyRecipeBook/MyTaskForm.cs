using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class MyTaskForm : Form
    {
        QueryToDataBase queryToDataBase = new QueryToDataBase();

        public MyTaskForm()
        {
            InitializeComponent();
        }

        private void MyTaskForm_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;

            if (dataGridView1 != null)
            {
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
                dataGridView1.CellClick += dataGridView1_CellClick;
            }

            UpdateDGV();
        }

        private void UpdateDGV()
        {
            string query = @"
                SELECT
                    t.TaskId AS 'ID',
                    t.TaskName AS 'Task Name',
                    t.DueDate AS 'Due Date',
                    t.TaskDescription AS 'Description',
                    t.Priority AS 'Priority',
                    t.IsCompleted AS 'Completed'
                FROM Tasks t
                WHERE t.UserId = " + AuthorizedUser.Id + @"
                ORDER BY t.IsCompleted, t.DueDate";

            dataGridView1.DataSource = queryToDataBase.getTable(query);
            
            // Add checkbox column for IsCompleted if not exists
            if (dataGridView1.Columns["ToggleComplete"] == null)
            {
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.HeaderText = "✓";
                checkBoxColumn.Name = "ToggleComplete";
                checkBoxColumn.Width = 40;
                dataGridView1.Columns.Insert(0, checkBoxColumn);
            }

            // Update checkbox values based on IsCompleted
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].Cells["Completed"].Value != null)
                {
                    bool isCompleted = Convert.ToBoolean(dataGridView1.Rows[i].Cells["Completed"].Value);
                    dataGridView1.Rows[i].Cells["ToggleComplete"].Value = isCompleted;
                }
            }
        }

        private int? GetSelectedTaskId()
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                var row = dataGridView1.SelectedRows[0];

                if (row.Cells["ID"].Value != null && int.TryParse(row.Cells["ID"].Value.ToString(), out int id))
                {
                    return id;
                }

                MessageBox.Show("Empty row selected!", "Error");
                return null;
            }

            MessageBox.Show("Select one row!", "Error");
            return null;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int? id = GetSelectedTaskId();
            if (id == null) return;

            try
            {
                TaskForm newForm = new TaskForm(id.Value);
                newForm.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening task:\n" + ex.Message, "Error");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle checkbox column click to toggle completion
            if (e.ColumnIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "ToggleComplete" && e.RowIndex >= 0)
            {
                int? id = null;
                if (dataGridView1.Rows[e.RowIndex].Cells["ID"].Value != null)
                {
                    id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
                }

                if (id.HasValue)
                {
                    bool currentValue = dataGridView1.Rows[e.RowIndex].Cells["Completed"].Value != null 
                        && Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells["Completed"].Value);
                    
                    ToggleTaskCompletion(id.Value, !currentValue);
                }
            }
        }

        private void ToggleTaskCompletion(int taskId, bool isCompleted)
        {
            int isCompletedInt = isCompleted ? 1 : 0;
            string query = $@"
                UPDATE Tasks 
                SET IsCompleted = {isCompletedInt}
                WHERE TaskId = {taskId}
                  AND UserId = {AuthorizedUser.Id}";

            try
            {
                queryToDataBase.giveQuery(query);
                UpdateDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error toggling task completion:\n" + ex.Message, "Error");
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                AddTaskForm newForm = new AddTaskForm(this);
                newForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening add form:\n" + ex.Message, "Error");
            }
        }

        private void changeBtn_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedTaskId();
            if (id == null) return;

            try
            {
                UpdateTaskForm newForm = new UpdateTaskForm(this, id.Value);
                newForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening edit form:\n" + ex.Message, "Error");
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedTaskId();
            if (id == null) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            string query = $@"
                DELETE FROM Tasks 
                WHERE TaskId = {id.Value}
                  AND UserId = {AuthorizedUser.Id}";

            try
            {
                queryToDataBase.giveQuery(query);
                UpdateDGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting task:\n" + ex.Message, "Error");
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

        public void RefreshTasks()
        {
            UpdateDGV();
        }
    }
}
