using Service.Models;
using Service.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Register : Form
    {
        private PlatformManager manager;

        public Register(PlatformManager manager)
        {
            InitializeComponent();
            this.manager = manager;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Main main = new Main(manager, null);
            main.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string login = textBox2.Text.Trim();
            string password = textBox3.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заповніть всі поля!");
                return;
            }

            var user = new ClientUser(name)
            {
                Login = login,
                Password = password,
                Rating = 0,
                Balance = 0
            };

            bool result = manager.AddUser(user);

            if (result)
            {
                MessageBox.Show("Реєстрація успішна!");

                Main main = new Main(manager, user);
                main.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Помилка реєстрації");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login existingLogin = Application.OpenForms
                .OfType<Login>()
                .FirstOrDefault();

            if (existingLogin != null)
            {
                existingLogin.Show();
                existingLogin.Activate();
            }
            else
            {
                Login login = new Login(manager);
                login.Show();
            }

            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click_1(object sender, EventArgs e) { }
    }
}