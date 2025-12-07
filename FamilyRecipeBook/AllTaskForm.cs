using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class AllTaskForm : Form
    {
        QueryToDataBase queryToDataBase = new QueryToDataBase();

        public AllTaskForm()
        {
            InitializeComponent();
        }

        private void AllTaskForm_Load(object sender, EventArgs e)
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
                    u.FullName AS 'Author'
                FROM Tasks t
                LEFT JOIN Users u ON t.UserId = u.UserId
                WHERE t.IsCompleted = 0
                ORDER BY t.DueDate
            ";

            try
            {
                dataGridView1.DataSource = queryToDataBase.getTable(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tasks:\n" + ex.Message, "Error");
            }
        }

        private int? GetSelectedTaskId()
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                var row = dataGridView1.SelectedRows[0];

                if (row.Cells[0].Value != null &&
                    int.TryParse(row.Cells[0].Value.ToString(), out int id))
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

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
