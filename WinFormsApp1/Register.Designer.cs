namespace WinFormsApp1
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            textBox1 = new TextBox();
            label5 = new Label();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Click += button2_Click;
            button2.Anchor = AnchorStyles.None;
            button2.BackColor = Color.MediumBlue;
            button2.Font = new Font("Microsoft Sans Serif", 14F);
            button2.ForeColor = Color.Lime;
            button2.Location = new Point(249, 402);
            button2.Name = "button2";
            button2.Size = new Size(197, 49);
            button2.TabIndex = 1;
            button2.Text = "Реєстрація";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.Click += button3_Click;
            button3.Anchor = AnchorStyles.None;
            button3.BackColor = Color.MediumBlue;
            button3.Font = new Font("Microsoft Sans Serif", 14F);
            button3.ForeColor = Color.FromArgb(0, 192, 0);
            button3.Location = new Point(249, 458);
            button3.Name = "button3";
            button3.Size = new Size(197, 45);
            button3.TabIndex = 2;
            button3.Text = "Вхід";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.None;
            textBox2.Font = new Font("Microsoft Sans Serif", 14F);
            textBox2.Location = new Point(251, 286);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(192, 29);
            textBox2.TabIndex = 6;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Javanese Text", 30F);
            label3.ForeColor = Color.DarkGreen;
            label3.Location = new Point(185, 61);
            label3.Name = "label3";
            label3.Size = new Size(325, 91);
            label3.TabIndex = 7;
            label3.Text = "Реєстрація";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.MediumBlue;
            label4.Font = new Font("Microsoft Sans Serif", 36F);
            label4.ForeColor = Color.FromArgb(0, 192, 0);
            label4.Location = new Point(211, 2);
            label4.Name = "label4";
            label4.Size = new Size(273, 55);
            label4.TabIndex = 8;
            label4.Text = "ServiceHub";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(698, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(83, 53);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 89F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 1, 0);
            tableLayoutPanel1.Controls.Add(label4, 0, 0);
            tableLayoutPanel1.Controls.Add(label3, 0, 1);
            tableLayoutPanel1.Controls.Add(label5, 0, 2);
            tableLayoutPanel1.Controls.Add(button1, 0, 10);
            tableLayoutPanel1.Controls.Add(button3, 0, 9);
            tableLayoutPanel1.Controls.Add(button2, 0, 8);
            tableLayoutPanel1.Controls.Add(label1, 0, 6);
            tableLayoutPanel1.Controls.Add(label2, 0, 4);
            tableLayoutPanel1.Controls.Add(textBox3, 0, 7);
            tableLayoutPanel1.Controls.Add(textBox2, 0, 5);
            tableLayoutPanel1.Controls.Add(textBox1, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 11;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 38.3116875F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 61.6883125F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableLayoutPanel1.Size = new Size(784, 561);
            tableLayoutPanel1.TabIndex = 11;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.None;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Microsoft Sans Serif", 14F);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(251, 198);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(192, 29);
            textBox1.TabIndex = 7;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 14F);
            label5.Location = new Point(282, 159);
            label5.Name = "label5";
            label5.Size = new Size(131, 24);
            label5.TabIndex = 16;
            label5.Text = "Введіть логін";
            label5.Click += label5_Click_1;
            // 
            // button1
            // 
            button1.Click += button1_Click;
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.MediumBlue;
            button1.Font = new Font("Microsoft Sans Serif", 14F);
            button1.ForeColor = Color.FromArgb(0, 192, 0);
            button1.Location = new Point(249, 514);
            button1.Name = "button1";
            button1.Size = new Size(197, 41);
            button1.TabIndex = 17;
            button1.Text = "Гість";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14F);
            label1.Location = new Point(272, 329);
            label1.Name = "label1";
            label1.Size = new Size(150, 24);
            label1.TabIndex = 15;
            label1.Text = "Введіть пароль";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14F);
            label2.Location = new Point(289, 245);
            label2.Name = "label2";
            label2.Size = new Size(117, 24);
            label2.TabIndex = 18;
            label2.Text = "Введіть ім'я";
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.None;
            textBox3.Font = new Font("Microsoft Sans Serif", 14F);
            textBox3.Location = new Point(251, 365);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(192, 29);
            textBox3.TabIndex = 19;
            // 
            // Register
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(784, 561);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(800, 600);
            Name = "Register";
            Text = "Form1";
            //TransparencyKey = Color.White;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox textBox1;
        private Label label1;
        private Label label5;
        private Button button1;
        private Label label2;
        private TextBox textBox3;
    }
}
