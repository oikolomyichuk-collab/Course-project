namespace WinFormsApp1
{
    partial class AdminPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminPanel));
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            label4 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button4 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 186F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 182F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 189F));
            tableLayoutPanel1.Controls.Add(pictureBox2, 0, 0);
            tableLayoutPanel1.Controls.Add(label3, 1, 1);
            tableLayoutPanel1.Controls.Add(textBox1, 2, 1);
            tableLayoutPanel1.Controls.Add(label1, 1, 2);
            tableLayoutPanel1.Controls.Add(textBox2, 2, 2);
            tableLayoutPanel1.Controls.Add(label2, 1, 3);
            tableLayoutPanel1.Controls.Add(label4, 1, 4);
            tableLayoutPanel1.Controls.Add(textBox3, 2, 3);
            tableLayoutPanel1.Controls.Add(textBox4, 2, 4);
            tableLayoutPanel1.Controls.Add(button4, 3, 1);
            tableLayoutPanel1.Controls.Add(button1, 3, 2);
            tableLayoutPanel1.Controls.Add(button2, 3, 3);
            tableLayoutPanel1.Controls.Add(button5, 4, 4);
            tableLayoutPanel1.Controls.Add(button3, 3, 4);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.MaximumSize = new Size(1920, 1080);
            tableLayoutPanel1.MinimumSize = new Size(700, 500);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 51.304348F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.695652F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 97F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 204F));
            tableLayoutPanel1.Size = new Size(784, 561);
            tableLayoutPanel1.TabIndex = 14;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(86, 70);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14F);
            label3.Location = new Point(102, 88);
            label3.Name = "label3";
            label3.Size = new Size(114, 48);
            label3.TabIndex = 34;
            label3.Text = "Створення категорії";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.None;
            textBox1.Location = new Point(230, 101);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(180, 23);
            textBox1.TabIndex = 33;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14F);
            label1.Location = new Point(103, 173);
            label1.Name = "label1";
            label1.Size = new Size(113, 48);
            label1.TabIndex = 35;
            label1.Text = "Видалення категорії";
            label1.Click += label1_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.None;
            textBox2.Location = new Point(234, 186);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(171, 23);
            textBox2.TabIndex = 37;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14F);
            label2.Location = new Point(100, 277);
            label2.Name = "label2";
            label2.Size = new Size(119, 48);
            label2.TabIndex = 36;
            label2.Text = "Видалення оголошення";
            label2.Click += label2_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 14F);
            label4.Location = new Point(97, 410);
            label4.Name = "label4";
            label4.Size = new Size(124, 96);
            label4.TabIndex = 38;
            label4.Text = "Блокування/розблокування користувача";
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.None;
            textBox3.Location = new Point(230, 289);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(180, 23);
            textBox3.TabIndex = 39;
            // 
            // textBox4
            // 
            textBox4.Anchor = AnchorStyles.None;
            textBox4.Location = new Point(230, 447);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(180, 23);
            textBox4.TabIndex = 40;
            // 
            // button4
            // 
            button4.Click += button4_Click;
            button4.Anchor = AnchorStyles.None;
            button4.BackColor = Color.FromArgb(0, 192, 0);
            button4.Font = new Font("Microsoft Sans Serif", 15F);
            button4.Location = new Point(447, 86);
            button4.Name = "button4";
            button4.Size = new Size(113, 53);
            button4.TabIndex = 41;
            button4.Text = "Створити";
            button4.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Click += button1_Click;
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.FromArgb(0, 192, 0);
            button1.Font = new Font("Microsoft Sans Serif", 15F);
            button1.Location = new Point(447, 171);
            button1.Name = "button1";
            button1.Size = new Size(113, 53);
            button1.TabIndex = 42;
            button1.Text = "Видалити";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.Click += button2_Click;
            button2.Anchor = AnchorStyles.None;
            button2.BackColor = Color.FromArgb(0, 192, 0);
            button2.Font = new Font("Microsoft Sans Serif", 15F);
            button2.Location = new Point(447, 274);
            button2.Name = "button2";
            button2.Size = new Size(113, 53);
            button2.TabIndex = 43;
            button2.Text = "Видалити";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.Click += button3_Click;
            button3.Anchor = AnchorStyles.None;
            button3.BackColor = Color.FromArgb(0, 192, 0);
            button3.Font = new Font("Microsoft Sans Serif", 15F);
            button3.Location = new Point(441, 432);
            button3.Name = "button3";
            button3.Size = new Size(125, 53);
            button3.TabIndex = 44;
            button3.Text = "Блокувати";
            button3.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.Click += button5_Click;
            button5.Anchor = AnchorStyles.None;
            button5.BackColor = Color.FromArgb(0, 192, 0);
            button5.Font = new Font("Microsoft Sans Serif", 15F);
            button5.Location = new Point(610, 432);
            button5.Name = "button5";
            button5.Size = new Size(158, 53);
            button5.TabIndex = 45;
            button5.Text = "Розблокувати";
            button5.UseVisualStyleBackColor = false;
            // 
            // AdminPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(784, 561);
            Controls.Add(tableLayoutPanel1);
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(800, 600);
            Name = "AdminPanel";
            Text = "AdminPanelcs";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private Label label4;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button button4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button5;
    }
}