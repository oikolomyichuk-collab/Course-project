using Service.Models;
using Service.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Login : Form
    {
        private PlatformManager manager;

        public Login(PlatformManager manager)
        {
            InitializeComponent();
            this.manager = manager;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (login == "admin" && password == "admin")
            {
                Admin admin = new Admin("admin");

                AdminPanel adminPanel = new AdminPanel(manager, admin);
                adminPanel.Show();

                this.Hide();
                return;
            }

            var user = manager.Users.FirstOrDefault(u =>
                !string.IsNullOrWhiteSpace(u.Login) &&
                !string.IsNullOrWhiteSpace(u.Password) &&
                u.Login.Trim() == login &&
                u.Password.Trim() == password);

            if (user != null)
            {
                if (user.IsBlocked)
                {
                    MessageBox.Show("Ви заблоковані!");
                    return;
                }

                MessageBox.Show("Вхід успішний!");

                Main main = new Main(manager, user);
                main.Show();

                this.Hide();
                return;
            }

            MessageBox.Show("Користувача з такими даними не існує");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Register register = new Register(manager);
            register.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}