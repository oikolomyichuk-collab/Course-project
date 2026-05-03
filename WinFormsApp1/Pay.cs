using Service.Models;
using Service.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Pay : Form
    {
        private PlatformManager manager;
        private string selectedService;
        private ClientUser currentUser;
        private Form previousForm;

        public Pay(
            PlatformManager manager,
            string selectedService,
            ClientUser currentUser,
            Form previousForm)
        {
            InitializeComponent();

            this.manager = manager;
            this.selectedService = selectedService;
            this.currentUser = currentUser;
            this.previousForm = previousForm;

            label1.Text = selectedService;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Виберіть спосіб оплати!");
                return;
            }

            if (radioButton1.Checked)
            {
                ShowCardPaymentWindow();
                return;
            }

            if (radioButton2.Checked)
            {
                MessageBox.Show("Очікуйте майстра");

                Main main = new Main(manager, currentUser);
                main.Show();

                this.Hide();
            }
        }

        private void ShowCardPaymentWindow()
        {
            Form cardForm = new Form();
            cardForm.Text = "Оплата карткою";
            cardForm.Size = new Size(350, 260);
            cardForm.StartPosition = FormStartPosition.CenterScreen;

            Label labelCard = new Label()
            {
                Text = "Номер картки:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            TextBox textCard = new TextBox()
            {
                Location = new Point(140, 20),
                Width = 160
            };

            Label labelDate = new Label()
            {
                Text = "Дата картки:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            TextBox textDate = new TextBox()
            {
                Location = new Point(140, 60),
                Width = 160
            };

            textDate.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                    return;
                }

                if (textDate.Text.Length == 2 && e.KeyChar != (char)Keys.Back)
                {
                    textDate.Text += "/";
                    textDate.SelectionStart = textDate.Text.Length;
                }

                if (textDate.Text.Length >= 5 && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            };

            Label labelCvc = new Label()
            {
                Text = "CVC код:",
                Location = new Point(20, 100),
                AutoSize = true
            };

            TextBox textCvc = new TextBox()
            {
                Location = new Point(140, 100),
                Width = 160,
                PasswordChar = '*'
            };

            Button buttonOk = new Button()
            {
                Text = "OK",
                Location = new Point(140, 150)
            };

            buttonOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textCard.Text) ||
                    string.IsNullOrWhiteSpace(textDate.Text) ||
                    string.IsNullOrWhiteSpace(textCvc.Text))
                {
                    MessageBox.Show("Заповніть всі поля!");
                    return;
                }

                if (textDate.Text.Length != 5 || !textDate.Text.Contains("/"))
                {
                    MessageBox.Show("Невірний формат дати (MM/YY)");
                    return;
                }

                string[] parts = textDate.Text.Split('/');

                int month = int.Parse(parts[0]);
                int year = int.Parse(parts[1]);

                if (month < 1 || month > 12)
                {
                    MessageBox.Show("Місяць має бути від 01 до 12");
                    return;
                }

                if (year < 24 || year > 50)
                {
                    MessageBox.Show("Невірний рік");
                    return;
                }

                cardForm.Close();

                MessageBox.Show("Оплата успішна! Очікуйте майстра");

                Main main = new Main(manager, currentUser);
                main.Show();

                this.Hide();
            };

            cardForm.Controls.Add(labelCard);
            cardForm.Controls.Add(textCard);
            cardForm.Controls.Add(labelDate);
            cardForm.Controls.Add(textDate);
            cardForm.Controls.Add(labelCvc);
            cardForm.Controls.Add(textCvc);
            cardForm.Controls.Add(buttonOk);

            cardForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }
    }
}