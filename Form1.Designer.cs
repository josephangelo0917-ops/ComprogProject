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
            if (disposing && (components != null))
            {
                components.Dispose();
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
            Create = new Button();
            textBox1 = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            panel4 = new Panel();
            vScrollBar1 = new VScrollBar();
            Delete = new Button();
            Complete = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // Create
            // 
            Create.BackColor = Color.Green;
            Create.Cursor = Cursors.Hand;
            Create.FlatStyle = FlatStyle.Popup;
            Create.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Create.ForeColor = SystemColors.ButtonFace;
            Create.Location = new Point(464, 175);
            Create.Margin = new Padding(3, 2, 3, 2);
            Create.Name = "Create";
            Create.Size = new Size(228, 60);
            Create.TabIndex = 0;
            Create.Text = "+ Create task";
            Create.UseVisualStyleBackColor = false;
            Create.Click += Create_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Cursor = Cursors.Hand;
            textBox1.Font = new Font("Segoe UI", 25F);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(21, 175);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(390, 44);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(110, 0, 255);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-6, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(868, 136);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.Font = new Font("Gill Sans Ultra Bold Condensed", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(336, 33);
            label1.Name = "label1";
            label1.Size = new Size(226, 58);
            label1.TabIndex = 0;
            label1.Text = "To DO LIST";
            label1.Click += label1_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(vScrollBar1);
            panel4.Location = new Point(21, 259);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(390, 414);
            panel4.TabIndex = 4;
            panel4.Paint += panel4_Paint;
            // 
            // vScrollBar1
            // 
            vScrollBar1.Location = new Point(797, 0);
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(26, 391);
            vScrollBar1.TabIndex = 0;
            // 
            // Delete
            // 
            Delete.BackColor = Color.DarkRed;
            Delete.Cursor = Cursors.Hand;
            Delete.FlatStyle = FlatStyle.Popup;
            Delete.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delete.ForeColor = SystemColors.ButtonFace;
            Delete.Location = new Point(464, 365);
            Delete.Margin = new Padding(3, 2, 3, 2);
            Delete.Name = "Delete";
            Delete.Size = new Size(228, 60);
            Delete.TabIndex = 5;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // Complete
            // 
            Complete.BackColor = Color.Goldenrod;
            Complete.Cursor = Cursors.Hand;
            Complete.FlatStyle = FlatStyle.Popup;
            Complete.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Complete.ForeColor = SystemColors.ButtonFace;
            Complete.Location = new Point(464, 268);
            Complete.Margin = new Padding(3, 2, 3, 2);
            Complete.Name = "Complete";
            Complete.Size = new Size(228, 60);
            Complete.TabIndex = 6;
            Complete.Text = "Complete";
            Complete.UseVisualStyleBackColor = false;
            Complete.Click += Complete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(859, 715);
            Controls.Add(Complete);
            Controls.Add(Delete);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(textBox1);
            Controls.Add(Create);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(877, 760);
            MinimizeBox = false;
            Name = "Form1";
            Padding = new Padding(18, 15, 18, 15);
            Text = "APP";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Create;
        private TextBox textBox1;
        private Panel panel1;
        private Label label1;
        private Panel panel4;
        private VScrollBar vScrollBar1;
        private Button Delete;
        private Button Complete;
    }
}
