using Service.Models;
using Service.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Main : Form
    {
        private PlatformManager manager;
        private ClientUser currentUser;

        public Main(PlatformManager manager, ClientUser currentUser = null)
        {
            InitializeComponent();

            this.manager = manager;
            this.currentUser = currentUser;

            this.Load += Main_Load;
            button1.Click += button1_Click;
        }

        private void Main_Load(object sender, EventArgs e)
        {
            RefreshCategories();
        }

        private void RefreshCategories()
        {
            panelCategories.Controls.Clear();

            int x = 20;
            int y = 20;

            foreach (var category in manager.Categories)
            {
                Label lbl = new Label();
                lbl.Text = category.Name;
                lbl.AutoSize = true;
                lbl.ForeColor = Color.Blue;
                lbl.Cursor = Cursors.Hand;
                lbl.Location = new Point(x, y);

                lbl.Click += (s, e) =>
                {
                    Serv servForm = new Serv(manager, category, currentUser, this);
                    servForm.Show();
                    this.Hide();
                };

                panelCategories.Controls.Add(lbl);
                y += 30;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Щоб створити оголошення, потрібно увійти в систему!");
                return;
            }

            CreateOrder createOrder = new CreateOrder(manager, currentUser, this);
            createOrder.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = textBox3.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть назву категорії");
                return;
            }

            var category = manager.Categories
                .FirstOrDefault(c => c.Name.ToLower() == name);

            panelCategories.Controls.Clear();

            if (category != null)
            {
                Label lbl = new Label();
                lbl.Text = category.Name;
                lbl.AutoSize = true;
                lbl.ForeColor = Color.Red;
                lbl.Cursor = Cursors.Hand;
                lbl.Location = new Point(20, 20);

                lbl.Click += (s, ev) =>
                {
                    Serv servForm = new Serv(manager, category, currentUser, this);
                    servForm.Show();
                    this.Hide();
                };

                panelCategories.Controls.Add(lbl);
            }
            else
            {
                MessageBox.Show("Категорію не знайдено");
                RefreshCategories();
            }
        }
    }
}