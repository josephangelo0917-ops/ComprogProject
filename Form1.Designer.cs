namespace project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            button1 = new Button();
            textBox1 = new TextBox();
            priorityLabel = new Label();
            priorityComboBox = new ComboBox();
            dueDateLabel = new Label();
            dueDatePicker = new DateTimePicker();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            historyButton = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button2 = new Button();
            panel4 = new Panel();
            dateTimer = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 192, 0);
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(699, 192);
            button1.Name = "button1";
            button1.Size = new Size(260, 80);
            button1.TabIndex = 3;
            button1.Text = "+ Create task";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Cursor = Cursors.Hand;
            textBox1.Font = new Font("Segoe UI", 25F);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(20, 192);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(402, 80);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            //
            // priorityLabel
            //
            priorityLabel.AutoSize = true;
            priorityLabel.Location = new Point(435, 198);
            priorityLabel.Name = "priorityLabel";
            priorityLabel.TabIndex = 1;
            priorityLabel.Text = "Priority";
            //
            // priorityComboBox
            //
            priorityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            priorityComboBox.Location = new Point(435, 225);
            priorityComboBox.Name = "priorityComboBox";
            priorityComboBox.Size = new Size(101, 28);
            priorityComboBox.TabIndex = 1;
            //
            // dueDateLabel
            //
            dueDateLabel.AutoSize = true;
            dueDateLabel.Location = new Point(550, 198);
            dueDateLabel.Name = "dueDateLabel";
            dueDateLabel.TabIndex = 2;
            dueDateLabel.Text = "Due date";
            //
            // dueDatePicker
            //
            dueDatePicker.AccessibleName = "Optional due date";
            dueDatePicker.CustomFormat = "MMM d, yyyy";
            dueDatePicker.Format = DateTimePickerFormat.Custom;
            dueDatePicker.Location = new Point(550, 225);
            dueDatePicker.Name = "dueDatePicker";
            dueDatePicker.ShowCheckBox = true;
            dueDatePicker.Checked = false;
            dueDatePicker.Size = new Size(135, 27);
            dueDatePicker.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(110, 0, 255);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-7, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(992, 181);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.Font = new Font("Gill Sans Ultra Bold Condensed", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(22, 28);
            label1.Name = "label1";
            label1.Size = new Size(650, 131);
            label1.TabIndex = 0;
            label1.Text = "To DO LIST";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(historyButton);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button2);
            panel2.Location = new Point(20, 287);
            panel2.Name = "panel2";
            panel2.Size = new Size(940, 100);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            //
            // historyButton
            //
            historyButton.Cursor = Cursors.Hand;
            historyButton.Location = new Point(757, 0);
            historyButton.Name = "historyButton";
            historyButton.Size = new Size(160, 28);
            historyButton.TabIndex = 2;
            historyButton.Text = "Completion History";
            historyButton.UseVisualStyleBackColor = true;
            historyButton.Click += historyButton_Click;
            //
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Blue;
            button3.Location = new Point(26, 33);
            button3.Name = "button3";
            button3.Size = new Size(120, 37);
            button3.TabIndex = 3;
            button3.Text = "All()";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Cursor = Cursors.Hand;
            button4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.Blue;
            button4.Location = new Point(152, 33);
            button4.Name = "button4";
            button4.Size = new Size(120, 37);
            button4.TabIndex = 4;
            button4.Text = "Active()";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.Blue;
            button5.Location = new Point(278, 33);
            button5.Name = "button5";
            button5.Size = new Size(120, 37);
            button5.TabIndex = 5;
            button5.Text = "Completed()";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Red;
            button2.Location = new Point(666, 31);
            button2.Name = "button2";
            button2.Size = new Size(251, 37);
            button2.TabIndex = 7;
            button2.Text = "🖌️Clear Completed";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel4
            // 
            panel4.Location = new Point(20, 409);
            panel4.Name = "panel4";
            panel4.Size = new Size(940, 521);
            panel4.TabIndex = 5;
            panel4.Paint += panel4_Paint;
            //
            // dateTimer
            //
            dateTimer.Interval = 30000;
            dateTimer.Tick += dateTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(982, 953);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dueDatePicker);
            Controls.Add(dueDateLabel);
            Controls.Add(priorityComboBox);
            Controls.Add(priorityLabel);
            Controls.Add(textBox1);
            Controls.Add(button1);
            MaximumSize = new Size(1000, 1000);
            MinimizeBox = false;
            Name = "Form1";
            Padding = new Padding(20);
            Text = "APP";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label priorityLabel;
        private ComboBox priorityComboBox;
        private Label dueDateLabel;
        private DateTimePicker dueDatePicker;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Button historyButton;
        private Button button2;
        private Panel panel4;
        private Button button5;
        private Button button4;
        private Button button3;
        private System.Windows.Forms.Timer dateTimer;
    }
}
