using System;
using System.Drawing;
using System.Windows.Forms;

namespace project
{
    public partial class Form1 : Form
    {
        private static readonly string[] priorityLevels = { "Low", "Medium", "High" };
        private readonly List<CompletionEntry> completionHistory = new();
        private (TaskItem Task, int Index)? deletedTask;
        private DateOnly displayedDate;

        private sealed class TaskItem
        {
            public string Text { get; set; } = "";
            public string Priority { get; set; } = "Medium";
            public DateOnly? DueDate { get; set; }
            public bool IsCompleted { get; set; }
        }

        private sealed record CompletionEntry(string TaskText, DateTimeOffset CompletedAt);

        public Form1()
        {
            InitializeComponent();
            panel4.AutoScroll = true;
            priorityComboBox.Items.AddRange(priorityLevels);
            priorityComboBox.SelectedItem = "Medium";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
            {
                ArrangePanels();
                dateTimer.Start();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z))
            {
                if (textBox1.Focused && textBox1.CanUndo)
                {
                    textBox1.Undo();
                    return true;
                }

                if (UndoDelete())
                {
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string taskText = textBox1.Text.Trim();
            if (taskText == "")
            {
                MessageBox.Show("Please enter a task first.");
                return;
            }

            TaskItem task = new TaskItem();
            task.Text = taskText;
            task.Priority = priorityComboBox.Text;
            task.DueDate = ReadDueDate(dueDatePicker);
            panel4.Controls.Add(CreateTaskRow(task));
            ArrangePanels();

            textBox1.Clear();
            priorityComboBox.SelectedItem = "Medium";
            dueDatePicker.Value = DateTime.Today;
            dueDatePicker.Checked = false;
            textBox1.Focus();
        }

        private Panel CreateTaskRow(TaskItem task)
        {
            Panel rowPanel = new Panel();
            rowPanel.Size = new Size(900, 57);
            rowPanel.BorderStyle = BorderStyle.FixedSingle;
            rowPanel.BackColor = Color.White;
            rowPanel.Tag = task;

            CheckBox checkDone = new CheckBox();
            checkDone.AccessibleName = "Mark task complete";
            checkDone.Location = new Point(15, 9);
            checkDone.Size = new Size(20, 20);
            checkDone.Checked = task.IsCompleted;
            checkDone.CheckedChanged += CheckBox_CheckedChanged;

            Label lblTask = new Label();
            lblTask.Name = "lblTask";
            lblTask.AutoEllipsis = true;
            lblTask.Location = new Point(45, 7);
            lblTask.Size = new Size(660, 22);
            lblTask.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblPriority = new Label();
            lblPriority.Name = "lblPriority";
            lblPriority.Location = new Point(45, 31);
            lblPriority.Size = new Size(85, 20);

            Label lblDueDate = new Label();
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Location = new Point(140, 31);
            lblDueDate.Size = new Size(440, 20);

            Button btnEdit = new Button();
            btnEdit.Name = "btnEdit";
            btnEdit.Text = "Edit";
            btnEdit.Location = new Point(720, 12);
            btnEdit.Size = new Size(75, 30);
            btnEdit.Click += ActionButton_Click;

            Button btnDelete = new Button();
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(805, 12);
            btnDelete.Size = new Size(75, 30);
            btnDelete.Click += ActionButton_Click;

            rowPanel.Controls.Add(checkDone);
            rowPanel.Controls.Add(lblTask);
            rowPanel.Controls.Add(lblPriority);
            rowPanel.Controls.Add(lblDueDate);
            rowPanel.Controls.Add(btnEdit);
            rowPanel.Controls.Add(btnDelete);
            return rowPanel;
        }

        private void ActionButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button clickedButton ||
                clickedButton.Parent is not Panel currentRow ||
                currentRow.Tag is not TaskItem task)
            {
                return;
            }

            switch (clickedButton.Name)
            {
                case "btnEdit":
                    EditTask(task);
                    break;
                case "btnDelete":
                    deletedTask = (task, panel4.Controls.GetChildIndex(currentRow));
                    panel4.Controls.Remove(currentRow);
                    currentRow.Dispose();
                    ArrangePanels();
                    break;
            }
        }

        private bool UndoDelete()
        {
            if (deletedTask is not { } deleted)
            {
                return false;
            }

            Panel restoredRow = CreateTaskRow(deleted.Task);
            panel4.Controls.Add(restoredRow);
            panel4.Controls.SetChildIndex(restoredRow, deleted.Index);
            deletedTask = null;
            ArrangePanels();
            return true;
        }

        private void CheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox checkDone || checkDone.Parent?.Tag is not TaskItem task)
            {
                return;
            }

            task.IsCompleted = checkDone.Checked;
            if (task.IsCompleted)
            {
                completionHistory.Add(new CompletionEntry(task.Text, DateTimeOffset.Now));
            }

            ArrangePanels();
        }

        private void EditTask(TaskItem task)
        {
            using Form prompt = new Form();
            prompt.ClientSize = new Size(380, 188);
            prompt.Text = "Edit Task";
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
            prompt.MaximizeBox = false;
            prompt.MinimizeBox = false;

            TextBox inputBox = new TextBox();
            inputBox.Location = new Point(20, 20);
            inputBox.Width = 340;
            inputBox.Text = task.Text;

            Label editPriorityLabel = new Label();
            editPriorityLabel.Text = "Priority";
            editPriorityLabel.AutoSize = true;
            editPriorityLabel.Location = new Point(20, 66);

            ComboBox editPriorityComboBox = new ComboBox();
            editPriorityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            editPriorityComboBox.Location = new Point(95, 62);
            editPriorityComboBox.Width = 130;
            editPriorityComboBox.Items.AddRange(priorityLevels);
            editPriorityComboBox.SelectedItem = task.Priority;

            Label editDueDateLabel = new Label();
            editDueDateLabel.Text = "Due date";
            editDueDateLabel.AutoSize = true;
            editDueDateLabel.Location = new Point(20, 104);

            DateTimePicker editDueDatePicker = new DateTimePicker();
            editDueDatePicker.AccessibleName = "Due date";
            editDueDatePicker.Format = DateTimePickerFormat.Custom;
            editDueDatePicker.CustomFormat = "MMM d, yyyy";
            editDueDatePicker.ShowCheckBox = true;
            editDueDatePicker.Location = new Point(95, 100);
            editDueDatePicker.Width = 165;
            editDueDatePicker.Value = task.DueDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
            editDueDatePicker.Checked = task.DueDate.HasValue;

            DateOnly? updatedDueDate = task.DueDate;
            Button okButton = new Button();
            okButton.Text = "Save";
            okButton.Location = new Point(285, 145);
            okButton.Size = new Size(75, 28);
            okButton.DialogResult = DialogResult.OK;
            okButton.Click += (_, _) => updatedDueDate = ReadDueDate(editDueDatePicker);

            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(editPriorityLabel);
            prompt.Controls.Add(editPriorityComboBox);
            prompt.Controls.Add(editDueDateLabel);
            prompt.Controls.Add(editDueDatePicker);
            prompt.Controls.Add(okButton);
            prompt.AcceptButton = okButton;

            if (prompt.ShowDialog(this) == DialogResult.OK && inputBox.Text.Trim() != "")
            {
                task.Text = inputBox.Text.Trim();
                task.Priority = editPriorityComboBox.Text;
                task.DueDate = updatedDueDate;
                ArrangePanels();
            }
        }

        private static DateOnly? ReadDueDate(DateTimePicker picker)
        {
            return picker.Checked ? DateOnly.FromDateTime(picker.Value) : null;
        }

        private void ArrangePanels()
        {
            displayedDate = DateOnly.FromDateTime(DateTime.Today);
            Point scroll = panel4.AutoScrollPosition;
            int position = 1 + scroll.Y;
            panel4.SuspendLayout();
            for (int i = 0; i < panel4.Controls.Count; i++)
            {
                Control row = panel4.Controls[i];
                TaskItem task = (TaskItem)row.Tag!;
                bool overdue = !task.IsCompleted && task.DueDate < displayedDate;

                Color textColor = task.IsCompleted ? Color.Gray : Color.Black;
                var taskLabel = row.Controls["lblTask"]!;
                taskLabel.Text = task.Text;
                taskLabel.ForeColor = textColor;

                var priority = row.Controls["lblPriority"]!;
                priority.Text = task.Priority;
                priority.ForeColor = textColor;

                var dueDate = row.Controls["lblDueDate"]!;
                dueDate.Text = task.DueDate is DateOnly due
                    ? $"{(overdue ? "Overdue" : "Due")} {due:MMM d, yyyy}"
                    : "";
                dueDate.ForeColor = overdue ? Color.Firebrick : textColor;

                row.Location = new Point(10 + scroll.X, position);
                row.TabIndex = i;
                position += row.Height + 8;
            }
            panel4.ResumeLayout();
        }

        private void dateTimer_Tick(object? sender, EventArgs e)
        {
            if (displayedDate != DateOnly.FromDateTime(DateTime.Today))
            {
                ArrangePanels();
            }
        }

        private void historyButton_Click(object? sender, EventArgs e)
        {
            using Form historyForm = new Form();
            historyForm.Text = "Completion History";
            historyForm.StartPosition = FormStartPosition.CenterParent;
            historyForm.ClientSize = new Size(650, 360);
            historyForm.MinimizeBox = false;
            historyForm.ShowInTaskbar = false;

            if (completionHistory.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "No tasks completed yet.";
                emptyLabel.Dock = DockStyle.Fill;
                emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
                historyForm.Controls.Add(emptyLabel);
            }
            else
            {
                ListView historyList = new ListView();
                historyList.View = View.Details;
                historyList.Dock = DockStyle.Fill;
                historyList.FullRowSelect = true;
                historyList.Columns.Add("Task", 435);
                historyList.Columns.Add("Completed", 185);

                for (int i = completionHistory.Count - 1; i >= 0; i--)
                {
                    CompletionEntry entry = completionHistory[i];
                    ListViewItem row = new ListViewItem(entry.TaskText);
                    row.SubItems.Add(entry.CompletedAt.LocalDateTime.ToString("g"));
                    historyList.Items.Add(row);
                }

                historyForm.Controls.Add(historyList);
            }

            historyForm.ShowDialog(this);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}
