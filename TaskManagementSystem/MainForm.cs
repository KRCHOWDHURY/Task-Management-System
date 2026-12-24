using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TaskManagementSystem
{
    public partial class MainForm : Form
    {
        private readonly TaskManager taskManager = new TaskManager();
        private readonly User currentUser;

        // Task shown in the input fields (0 = no task selected)
        private int selectedTaskId = 0;

        // True when the user pressed Logout, false when the X was used
        public bool IsLoggedOut { get; private set; }

        public MainForm(User user)
        {
            InitializeComponent();

            // Kept here because the Designer can remove this line
            dgvTasks.AutoGenerateColumns = false;

            currentUser = user;
            lblUser.Text = "Signed in as: " + user.Username;
        }

        // LOAD TASKS FROM DATABASE
        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0;
            ClearForm();

            try
            {
                RefreshTasks();
            }
            catch (Exception ex)
            {
                ShowError(ex, "Cannot load tasks");
            }
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            dgvTasks.ClearSelection();
        }

        // ADD TASK
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                taskManager.Add(ReadTask(0), currentUser.UserId);
                ClearForm();
                RefreshTasks();
            }
            catch (Exception ex)
            {
                ShowError(ex, "Cannot add");
            }
        }

        // UPDATE TASK
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsTaskSelected())
                return;

            try
            {
                taskManager.Update(ReadTask(selectedTaskId));
                ClearForm();
                RefreshTasks();
            }
            catch (Exception ex)
            {
                ShowError(ex, "Cannot update");
            }
        }

        // DELETE TASK
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsTaskSelected())
                return;

            TaskItem task = taskManager.Find(selectedTaskId);

            DialogResult result = MessageBox.Show(
                "Delete task " + task + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                taskManager.Remove(selectedTaskId);
                ClearForm();
                RefreshTasks();
            }
            catch (Exception ex)
            {
                ShowError(ex, "Cannot delete");
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // LOGOUT BUTTON
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                IsLoggedOut = true;
                this.Close();
            }
        }

        // SEARCH AND FILTER
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowTasksInGrid();
        }

        private void cmbStatusFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ShowTasksInGrid();
        }

        // SELECT TASK FROM DATAGRIDVIEW (mouse or keyboard)
        private void dgvTasks_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowTask((TaskItem)dgvTasks.Rows[e.RowIndex].DataBoundItem);
        }

        private void dgvTasks_KeyUp(object sender, KeyEventArgs e)
        {
            bool isMoveKey =
                e.KeyCode == Keys.Up || e.KeyCode == Keys.Down ||
                e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown ||
                e.KeyCode == Keys.Home || e.KeyCode == Keys.End;

            if (isMoveKey && dgvTasks.CurrentRow != null)
                ShowTask((TaskItem)dgvTasks.CurrentRow.DataBoundItem);
        }

        // Show overdue tasks in red
        private void dgvTasks_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            TaskItem task =
                dgvTasks.Rows[e.RowIndex].DataBoundItem as TaskItem;

            if (task != null && task.IsOverdue)
                e.CellStyle.ForeColor = Color.Firebrick;
        }

        private void rdoDeadline_CheckedChanged(object sender, EventArgs e)
        {
            dtpDueDate.Enabled = rdoDeadline.Checked;
        }

        // HELPER METHODS
        private void RefreshTasks()
        {
            taskManager.Load();

            ShowTasksInGrid();
            UpdateSummary();
        }

        private void ShowTasksInGrid()
        {
            // The first filter option is "All"
            string status = cmbStatusFilter.SelectedIndex <= 0
                ? null
                : cmbStatusFilter.SelectedItem.ToString();

            dgvTasks.DataSource = new BindingList<TaskItem>(
                taskManager.Search(txtSearch.Text, status));

            SelectGridRow(selectedTaskId);
        }

        private void UpdateSummary()
        {
            lblSummary.Text =
                "Total: " + taskManager.Items.Count +
                "   |   Pending: " + CountByStatus(TaskItem.Pending) +
                "   |   In Progress: " + CountByStatus(TaskItem.InProgress) +
                "   |   Completed: " + CountByStatus(TaskItem.Completed) +
                "   |   Overdue: " + taskManager.Items.Count(t => t.IsOverdue);
        }

        private int CountByStatus(string status)
        {
            return taskManager.Items.Count(t => t.Status == status);
        }

        // Create a task object from the input fields
        private TaskItem ReadTask(int taskId)
        {
            string priority = Convert.ToString(cmbPriority.SelectedItem);
            string status = Convert.ToString(cmbStatus.SelectedItem);

            if (rdoDeadline.Checked)
            {
                return new DeadlineTask(
                    taskId, txtTitle.Text, txtDescription.Text,
                    txtAssignedTo.Text, priority, status,
                    currentUser.Username, dtpDueDate.Value);
            }

            return new FlexibleTask(
                taskId, txtTitle.Text, txtDescription.Text,
                txtAssignedTo.Text, priority, status,
                currentUser.Username);
        }

        // Fill the input fields from a task
        private void ShowTask(TaskItem task)
        {
            selectedTaskId = task.TaskId;

            txtTaskId.Text = task.TaskId.ToString();
            txtTitle.Text = task.Title;
            txtDescription.Text = task.Description;
            txtAssignedTo.Text = task.AssignedTo;
            cmbPriority.SelectedItem = task.Priority;
            cmbStatus.SelectedItem = task.Status;

            rdoDeadline.Checked = task.DueDate.HasValue;
            rdoFlexible.Checked = !task.DueDate.HasValue;
            dtpDueDate.Value = task.DueDate ?? DateTime.Today;

            SelectGridRow(task.TaskId);
        }

        private void ClearForm()
        {
            selectedTaskId = 0;

            txtTaskId.Text = "(new)";
            txtTitle.Clear();
            txtDescription.Clear();
            txtAssignedTo.Clear();
            cmbPriority.SelectedItem = "Medium";
            cmbStatus.SelectedItem = TaskItem.Pending;

            rdoFlexible.Checked = true;
            dtpDueDate.Value = DateTime.Today;
            dtpDueDate.Enabled = false;

            dgvTasks.ClearSelection();
            txtTitle.Focus();
        }

        // Highlight the row of the task shown in the input fields
        private void SelectGridRow(int taskId)
        {
            dgvTasks.ClearSelection();

            foreach (DataGridViewRow row in dgvTasks.Rows)
            {
                if (((TaskItem)row.DataBoundItem).TaskId == taskId)
                    row.Selected = true;
            }
        }

        private bool IsTaskSelected()
        {
            if (taskManager.Find(selectedTaskId) != null)
                return true;

            MessageBox.Show(
                "Please select a task first.",
                "No task selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return false;
        }

        private void ShowError(Exception ex, string title)
        {
            // Input and business-rule messages are written for the user;
            // every other exception comes from the database.
            bool isUserMistake =
                ex is ArgumentException || ex is InvalidOperationException;

            MessageBox.Show(
                isUserMistake ? ex.Message : "Database error: " + ex.Message,
                title,
                MessageBoxButtons.OK,
                isUserMistake ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
        }
    }
}
