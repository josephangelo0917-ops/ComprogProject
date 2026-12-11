using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            panel4.AutoScroll = true;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string taskText = textBox1.Text.Trim();


            //error code pag no inputed text
            if (!string.IsNullOrWhiteSpace(textBox1.Text.Trim()))
            {
                Panel rowPanel = new Panel();
                rowPanel.Size = new Size(900, 45);
                rowPanel.BorderStyle = BorderStyle.FixedSingle;
                rowPanel.BackColor = Color.White;

                //CheckBox
                CheckBox checkDone = new CheckBox();
                checkDone.Location = new Point(15, 13);
                checkDone.Size = new Size(20, 20);
                checkDone.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);

                Label lblTask = new Label();
                lblTask.Name = "lblTask";
                lblTask.Text = taskText;
                lblTask.Location = new Point(45, 13);
                lblTask.Size = new Size(660, 20);
                lblTask.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                //Edit Button
                var btnEdit = new System.Windows.Forms.Button();
                btnEdit.Name = "btnEdit";
                btnEdit.Text = "Edit";
                btnEdit.Location = new Point(720, 8);
                btnEdit.Size = new Size(75, 28);
                btnEdit.Click += new EventHandler(ActionButton_Click);

                //Delete Button 
                var btnDelete = new System.Windows.Forms.Button();
                btnDelete.Name = "btnDelete";
                btnDelete.Text = "Delete";
                btnDelete.Location = new Point(805, 8);
                btnDelete.Size = new Size(75, 28);
                btnDelete.Click += new EventHandler(ActionButton_Click);

                //controls
                rowPanel.Controls.Add(checkDone);
                rowPanel.Controls.Add(lblTask);
                rowPanel.Controls.Add(btnEdit);
                rowPanel.Controls.Add(btnDelete);

                //Add panel sa panel4
                panel4.Controls.Add(rowPanel);

                //Stack all row panels using a loop
                ArrangePanels();

                //Reset
                textBox1.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Please enter a task first.");
                return;
            }



            
        }

        private void ActionButton_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button clickedButton = (System.Windows.Forms.Button)sender;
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

            for (int i = 0; i < currentRow.Controls.Count; i++)
            {
                if (currentRow.Controls[i] is Label)
                {
                    Label lbl = (Label)currentRow.Controls[i];
                    if (checkDone.Checked)
                    {
                        lbl.ForeColor = Color.Gray;
                    }
                    else
                    {
                        lbl.Font = new Font(lbl.Font, FontStyle.Regular);
                        lbl.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void EditTask(Panel currentRow)
        {
            Label targetLabel = null;

            for (int i = 0; i < currentRow.Controls.Count; i++)
            {
                if (currentRow.Controls[i].Name == "lblTask")
                {
                    targetLabel = (Label)currentRow.Controls[i];
                    break;
                }
            }

            if (targetLabel != null)
            {
                string updatedText = ShowEditDialog(targetLabel.Text);
                if (updatedText != "")
                {
                    targetLabel.Text = updatedText;
                }
            }
        }

        private void ArrangePanels()
        {
            //para ma stack ang mga panel sa panel4
            int position = 1;

            for (int i = 0; i < panel4.Controls.Count; i++)
            {
                Control item = panel4.Controls[i];
                item.Location = new Point(10, position);
                position = position + item.Height + 8;
            }
        }

        private string ShowEditDialog(string currentText)
        {
            Form prompt = new Form();
            prompt.Width = 400;
            prompt.Height = 150;
            prompt.Text = "Edit Task";
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
            prompt.MaximizeBox = false;
            prompt.MinimizeBox = false;

            System.Windows.Forms.TextBox inputBox = new System.Windows.Forms.TextBox();
            inputBox.Left = 20;
            inputBox.Top = 20;
            inputBox.Width = 340;
            inputBox.Text = currentText;

            System.Windows.Forms.Button okButton = new System.Windows.Forms.Button();
            okButton.Text = "Save";
            okButton.Left = 285;
            okButton.Top = 60;
            okButton.Width = 75;
            okButton.DialogResult = DialogResult.OK;

            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(okButton);
            prompt.AcceptButton = okButton;

            if (prompt.ShowDialog() == DialogResult.OK)
            {
                return inputBox.Text.Trim();
            }

            return "";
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}