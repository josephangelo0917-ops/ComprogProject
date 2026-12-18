using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace project
{
    public partial class Form1 : Form
    {
        private class TaskInfo
        {
            public DateTime? DueDate;
            public int Priority;   // 0 = High, 1 = Medium, 2 = Low
            public int Order;      // creation order, keeps sorting stable
            public bool Done;      // checked = completed
        }

        private enum TaskFilter { All, Active, Completed }

        private TaskFilter currentFilter = TaskFilter.All;
        private int taskCounter = 0;

        public Form1()
        {
            InitializeComponent();
            panel4.AutoScroll = true;
            panel4.Resize += (s, e) => ArrangePanels();
            cmbPriority.SelectedIndex = 1;   // Medium by default
            dtpDue.Checked = false;          // no due date by default
            UpdateFilterButtons();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string taskText = textBox1.Text.Trim();

            if (taskText == "")
            {
                MessageBox.Show("Please enter a task first.");
                return;
            }

            TaskInfo info = new TaskInfo();
            info.Priority = cmbPriority.SelectedIndex < 0 ? 1 : cmbPriority.SelectedIndex;
            info.DueDate = dtpDue.Checked ? dtpDue.Value.Date : (DateTime?)null;
            info.Order = taskCounter++;
            info.Done = false;

            int rowWidth = GetRowWidth();

            Panel rowPanel = new Panel();
            rowPanel.Size = new Size(rowWidth, 55);
            rowPanel.BorderStyle = BorderStyle.FixedSingle;
            rowPanel.BackColor = Color.White;
            rowPanel.Tag = info;

            CheckBox checkDone = new CheckBox();
            checkDone.Location = new Point(15, 17);
            checkDone.Size = new Size(20, 20);
            checkDone.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);

            Label lblTask = new Label();
            lblTask.Name = "lblTask";
            lblTask.Text = taskText;
            lblTask.Location = new Point(45, 5);
            lblTask.Size = new Size(rowWidth - 45 - 180, 22);
            lblTask.AutoEllipsis = true;
            lblTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTask.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblInfo = new Label();
            lblInfo.Name = "lblInfo";
            lblInfo.Text = BuildInfoText(info);
            lblInfo.Location = new Point(45, 29);
            lblInfo.Size = new Size(rowWidth - 45 - 180, 18);
            lblInfo.AutoEllipsis = true;
            lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblInfo.ForeColor = PriorityColor(info.Priority);

            Button btnEdit = new Button();
            btnEdit.Name = "btnEdit";
            btnEdit.Text = "Edit";
            btnEdit.Size = new Size(75, 28);
            btnEdit.Location = new Point(rowWidth - 170, 12);
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Click += new EventHandler(ActionButton_Click);

            Button btnDelete = new Button();
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";
            btnDelete.Size = new Size(75, 28);
            btnDelete.Location = new Point(rowWidth - 85, 12);
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Click += new EventHandler(ActionButton_Click);

            rowPanel.Controls.Add(checkDone);
            rowPanel.Controls.Add(lblTask);
            rowPanel.Controls.Add(lblInfo);
            rowPanel.Controls.Add(btnEdit);
            rowPanel.Controls.Add(btnDelete);

            panel4.Controls.Add(rowPanel);

            ArrangePanels();

            textBox1.Clear();
            cmbPriority.SelectedIndex = 1;
            dtpDue.Checked = false;
            textBox1.Focus();
        }

        private void ActionButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            Panel currentRow = (Panel)clickedButton.Parent;

            switch (clickedButton.Name)
            {
                case "btnEdit":
                    EditTask(currentRow);
                    break;

                case "btnDelete":
                    panel4.Controls.Remove(currentRow);
                    currentRow.Dispose();
                    ArrangePanels();
                    break;
            }
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkDone = (CheckBox)sender;
            Panel currentRow = (Panel)checkDone.Parent;

            if (currentRow.Tag is TaskInfo info)
            {
                info.Done = checkDone.Checked;
            }

            foreach (Control c in currentRow.Controls)
            {
                if (c.Name == "lblTask")
                {
                    Label lbl = (Label)c;
                    if (checkDone.Checked)
                    {
                        lbl.Font = new Font(lbl.Font, FontStyle.Strikeout);
                        lbl.ForeColor = Color.Gray;
                    }
                    else
                    {
                        lbl.Font = new Font(lbl.Font, FontStyle.Regular);
                        lbl.ForeColor = Color.Black;
                    }
                }
            }

            ArrangePanels();
        }

        private void EditTask(Panel currentRow)
        {
            Label targetLabel = currentRow.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "lblTask");

            Label infoLabel = currentRow.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "lblInfo");

            CheckBox checkDone = currentRow.Controls.OfType<CheckBox>()
                .FirstOrDefault();

            if (targetLabel != null && currentRow.Tag is TaskInfo info)
            {
                string newText = targetLabel.Text;
                int newPriority = info.Priority;
                DateTime? newDue = info.DueDate;

                if (ShowEditDialog(ref newText, ref newPriority, ref newDue))
                {
                    targetLabel.Text = newText;
                    info.Priority = Math.Clamp(newPriority, 0, 2);
                    info.DueDate = newDue;

                    ApplyTaskDoneStyle(targetLabel, checkDone?.Checked ?? info.Done);

                    if (infoLabel != null)
                    {
                        infoLabel.Text = BuildInfoText(info);
                        infoLabel.ForeColor = PriorityColor(info.Priority);
                    }

                    ArrangePanels();
                }
            }
        }

        private static void ApplyTaskDoneStyle(Label lblTask, bool isDone)
        {
            Font oldFont = lblTask.Font;
            FontStyle targetStyle = isDone ? FontStyle.Strikeout : FontStyle.Regular;
            lblTask.Font = new Font(oldFont.FontFamily, oldFont.Size, targetStyle, oldFont.Unit);
            oldFont.Dispose();

            lblTask.ForeColor = isDone ? Color.Gray : Color.Black;
        }


        private void button3_Click(object sender, EventArgs e)
        {
            currentFilter = TaskFilter.All;
            UpdateFilterButtons();
            ArrangePanels();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            currentFilter = TaskFilter.Active;
            UpdateFilterButtons();
            ArrangePanels();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            currentFilter = TaskFilter.Completed;
            UpdateFilterButtons();
            ArrangePanels();
        }

        private void UpdateFilterButtons()
        {
            SetFilterButtonLook(button3, currentFilter == TaskFilter.All);
            SetFilterButtonLook(button4, currentFilter == TaskFilter.Active);
            SetFilterButtonLook(button5, currentFilter == TaskFilter.Completed);
        }

        private static void SetFilterButtonLook(Button btn, bool selected)
        {
            if (selected)
            {
                btn.BackColor = Color.LightSkyBlue;
                btn.Font = new Font(btn.Font, FontStyle.Bold);
            }
            else
            {
                btn.UseVisualStyleBackColor = true;
                btn.Font = new Font(btn.Font, FontStyle.Regular);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            List<Panel> completed = panel4.Controls.OfType<Panel>()
                .Where(p => p.Tag is TaskInfo t && t.Done)
                .ToList();

            if (completed.Count == 0)
            {
                MessageBox.Show("There are no completed tasks to clear.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete all " + completed.Count + " completed task(s)? This cannot be undone.",
                "Clear Completed",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            foreach (Panel row in completed)
            {
                panel4.Controls.Remove(row);
                row.Dispose();
            }

            ArrangePanels();
        }

        private int GetRowWidth()
        {
            return panel4.ClientSize.Width - 20 - SystemInformation.VerticalScrollBarWidth;
        }

        private static string BuildInfoText(TaskInfo info)
        {
            string[] names = { "High", "Medium", "Low" };
            string text = names[info.Priority] + " priority";
            text += info.DueDate.HasValue
                ? "   |   Due: " + info.DueDate.Value.ToString(
                    info.DueDate.Value.TimeOfDay == TimeSpan.Zero ? "MMM dd, yyyy" : "MMM dd, yyyy hh:mm tt")
                : "   |   No due date";
            return text;
        }

        private static Color PriorityColor(int priority)
        {
            if (priority == 0) return Color.Firebrick;
            if (priority == 1) return Color.DarkOrange;
            return Color.SeaGreen;
        }

        private bool PassesFilter(TaskInfo info)
        {
            switch (currentFilter)
            {
                case TaskFilter.Active: return !info.Done;
                case TaskFilter.Completed: return info.Done;
                default: return true;
            }
        }

        private bool isArranging = false;

        private void ArrangePanels()
        {
            if (isArranging)
            {
                return;
            }
            isArranging = true;

            try
            {
                panel4.AutoScrollPosition = new Point(0, 0);

                List<Panel> rows = panel4.Controls.OfType<Panel>()
                    .Where(p => p.Tag is TaskInfo)
                    .ToList();

                List<Panel> sorted = rows
                    .OrderBy(p => ((TaskInfo)p.Tag!).DueDate.HasValue ? 0 : 1)
                    .ThenBy(p => ((TaskInfo)p.Tag!).DueDate ?? DateTime.MaxValue)
                    .ThenBy(p => ((TaskInfo)p.Tag!).Priority)
                    .ThenBy(p => ((TaskInfo)p.Tag!).Order)
                    .ToList();

                int rowWidth = GetRowWidth();
                int position = 1;

                panel4.SuspendLayout();
                foreach (Panel item in sorted)
                {
                    bool show = PassesFilter((TaskInfo)item.Tag!);
                    item.Visible = show;
                    if (!show)
                    {
                        continue;
                    }

                    item.Width = rowWidth;
                    item.Location = new Point(10, position);
                    position = position + item.Height + 8;
                }
                panel4.ResumeLayout();
            }
            finally
            {
                isArranging = false;
            }
        }

        private bool ShowEditDialog(ref string text, ref int priority, ref DateTime? dueDate)
        {
            using (Form prompt = new Form())
            {
                prompt.Text = "Edit Task";
                prompt.ClientSize = new Size(380, 190);
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lblText = new Label { Text = "Task:", Left = 20, Top = 15, AutoSize = true };
                TextBox inputBox = new TextBox { Left = 20, Top = 35, Width = 340, Text = text };

                Label lblPri = new Label { Text = "Priority:", Left = 20, Top = 70, AutoSize = true };
                ComboBox cmbEditPriority = new ComboBox
                {
                    Left = 20,
                    Top = 90,
                    Width = 160,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbEditPriority.Items.AddRange(new object[] { "High priority", "Medium priority", "Low priority" });
                cmbEditPriority.SelectedIndex = Math.Clamp(priority, 0, 2);

                Label lblDue = new Label { Text = "Due date & time:", Left = 195, Top = 70, AutoSize = true };
                DateTimePicker dtpEditDue = new DateTimePicker
                {
                    Left = 195,
                    Top = 90,
                    Width = 165,
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "MMM dd, yyyy  hh:mm tt",
                    ShowCheckBox = true
                };
                if (dueDate.HasValue)
                {
                    dtpEditDue.Value = dueDate.Value;
                    dtpEditDue.Checked = true;
                }
                else
                {
                    dtpEditDue.Checked = false;
                }

                Button okButton = new Button
                {
                    Text = "Save",
                    Left = 200,
                    Top = 140,
                    Width = 75,
                    DialogResult = DialogResult.OK
                };
                Button cancelButton = new Button
                {
                    Text = "Cancel",
                    Left = 285,
                    Top = 140,
                    Width = 75,
                    DialogResult = DialogResult.Cancel
                };

                prompt.Controls.AddRange(new Control[]
                {
                    lblText, inputBox, lblPri, cmbEditPriority, lblDue, dtpEditDue, okButton, cancelButton
                });
                prompt.AcceptButton = okButton;
                prompt.CancelButton = cancelButton;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string newText = inputBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(newText))
                    {
                        MessageBox.Show("Task text cannot be empty.");
                        return false;
                    }

                    text = newText;
                    priority = cmbEditPriority.SelectedIndex < 0 ? 1 : Math.Clamp(cmbEditPriority.SelectedIndex, 0, 2);
                    dueDate = dtpEditDue.Checked ? dtpEditDue.Value : (DateTime?)null;
                    return true;
                }
            }

            return false;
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

        private void dtpDue_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
