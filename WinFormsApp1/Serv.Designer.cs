namespace WinFormsApp1
{
    partial class Serv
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Serv));
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            linkLabel3 = new LinkLabel();
            label2 = new Label();
            linkLabel1 = new LinkLabel();
            label5 = new Label();
            linkLabel4 = new LinkLabel();
            button3 = new Button();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 259F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 203F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.Controls.Add(label1, 1, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(linkLabel3, 0, 3);
            tableLayoutPanel1.Controls.Add(button3, 1, 4);
            tableLayoutPanel1.Controls.Add(label2, 1, 2);
            tableLayoutPanel1.Controls.Add(linkLabel1, 1, 3);
            tableLayoutPanel1.Controls.Add(label5, 2, 2);
            tableLayoutPanel1.Controls.Add(linkLabel4, 2, 3);
            tableLayoutPanel1.Controls.Add(pictureBox1, 3, 0);
            tableLayoutPanel1.Controls.Add(pictureBox2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.10811F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 51.89189F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 117F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 103F));
            tableLayoutPanel1.Size = new Size(784, 561);
            tableLayoutPanel1.TabIndex = 14;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(244, 68);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.MediumBlue;
            label1.Font = new Font("Microsoft Sans Serif", 14F);
            label1.ForeColor = Color.FromArgb(0, 192, 0);
            label1.Location = new Point(301, 102);
            label1.Name = "label1";
            label1.Size = new Size(157, 24);
            label1.TabIndex = 22;
            label1.Text = "Категорії послуг";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14F);
            label3.Location = new Point(90, 200);
            label3.Name = "label3";
            label3.Size = new Size(69, 24);
            label3.TabIndex = 26;
            label3.Text = "Армен";
            label3.Click += label3_Click;
            // 
            // linkLabel3
            //
            linkLabel3.Anchor = AnchorStyles.None;
            linkLabel3.AutoSize = true;
            linkLabel3.Font = new Font("Microsoft Sans Serif", 14F);
            linkLabel3.Location = new Point(14, 316);
            linkLabel3.Name = "linkLabel3";
            linkLabel3.Size = new Size(221, 96);
            linkLabel3.TabIndex = 27;
            linkLabel3.TabStop = true;
            linkLabel3.Text = "Оцінка: 3.5/5 Вартість послуг: від 1000 грн до 3000 грн за роботу На сайті вже 4 роки";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14F);
            label2.Location = new Point(340, 200);
            label2.Name = "label2";
            label2.Size = new Size(79, 24);
            label2.TabIndex = 32;
            label2.Text = "Валерій";
            // 
            // linkLabel1
            //
            linkLabel1.Anchor = AnchorStyles.None;
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Microsoft Sans Serif", 14F);
            linkLabel1.Location = new Point(269, 316);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(221, 96);
            linkLabel1.TabIndex = 34;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Оцінка: 4.4/5 Вартість послуг: від 2000 грн до 5000 грн за роботу На сайті вже 3.5 років";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 14F);
            label5.Location = new Point(570, 200);
            label5.Name = "label5";
            label5.Size = new Size(80, 24);
            label5.TabIndex = 33;
            label5.Text = "Євгеній";
            // 
            // linkLabel4
            //
            linkLabel4.Anchor = AnchorStyles.None;
            linkLabel4.AutoSize = true;
            linkLabel4.Font = new Font("Microsoft Sans Serif", 14F);
            linkLabel4.Location = new Point(513, 304);
            linkLabel4.Name = "linkLabel4";
            linkLabel4.Size = new Size(195, 120);
            linkLabel4.TabIndex = 28;
            linkLabel4.TabStop = true;
            linkLabel4.Text = "Оцінка: 4.9/5 Вартість послуг: від 1000 грн до 5000 грн за роботу На сайті вже 5 років";
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.None;
            button3.BackColor = Color.MediumBlue;
            button3.Font = new Font("Microsoft Sans Serif", 14F);
            button3.ForeColor = Color.Lime;
            button3.Location = new Point(319, 490);
            button3.Name = "button3";
            button3.Size = new Size(121, 37);
            button3.TabIndex = 47;
            button3.Text = "Назад";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(715, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(66, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 35;
            pictureBox1.TabStop = false;
            // 
            // Serv
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(784, 561);
            Controls.Add(tableLayoutPanel1);
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(800, 600);
            Name = "Serv";
            Text = "Serv";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label3;
        private LinkLabel linkLabel4;
        private LinkLabel linkLabel3;
        private Label label2;
        private LinkLabel linkLabel1;
        private Label label5;
        private Button button3;
        private PictureBox pictureBox1;
    }
}