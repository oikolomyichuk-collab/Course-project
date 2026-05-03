using Service.Models;
using Service.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class CreateOrder : Form
    {
        private PlatformManager manager;
        private ClientUser currentUser;
        private Form previousForm;

        public CreateOrder(PlatformManager manager, ClientUser currentUser, Form previousForm)
        {
            InitializeComponent();

            this.manager = manager;
            this.currentUser = currentUser;
            this.previousForm = previousForm;

            LoadCategories();

            button2.Click += button2_Click;
            button3.Click += button3_Click;
            textBox2.KeyPress += textBox2_KeyPress;
        }

        private void LoadCategories()
        {
            comboBox1.Items.Clear();

            foreach (var category in manager.Categories)
            {
                comboBox1.Items.Add(category.Name);
            }

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Виберіть категорію!");
                return;
            }

            string title = textBox1.Text.Trim();
            string priceText = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Опишіть послугу!");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введіть коректну ціну!");
                return;
            }

            var category = manager.Categories
                .FirstOrDefault(c => c.Name == comboBox1.SelectedItem.ToString());

            if (category == null)
            {
                MessageBox.Show("Категорію не знайдено!");
                return;
            }

            var order = currentUser.CreateOrder(title, title, category, price);

            if (order == null)
            {
                MessageBox.Show("Помилка створення оголошення!");
                return;
            }

            manager.AddOrder(order);

            MessageBox.Show("Оголошення створено!");

            previousForm.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}