using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace v1
{
    public partial class Form1 : Form
    {
        private string connString = "Data Source=rentals.db;Version=3;";

        // Объявляем элементы интерфейса в коде
        private TextBox txtAddress;
        private NumericUpDown numRooms;
        private TextBox txtPrice;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private DataGridView dgvApartments;

        public Form1()
        {
            InitializeComponent();
            BuildInterface(); // Создаем форму кодом
            InitDatabase();   // Создаем БД
            LoadApartments(); // Загружаем данные
        }

        // Метод программной отрисовки всех элементов
        private void BuildInterface()
        {
            this.Text = "Система аренды квартир (Версия 1.0)";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl1 = new Label { Text = "Адрес:", Location = new Point(20, 20), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(20, 40), Width = 200 };

            Label lbl2 = new Label { Text = "Комнат:", Location = new Point(240, 20), AutoSize = true };
            numRooms = new NumericUpDown { Location = new Point(240, 40), Width = 60, Minimum = 1, Maximum = 10, Value = 1 };

            Label lbl3 = new Label { Text = "Цена (руб./мес.):", Location = new Point(320, 20), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(320, 40), Width = 110 };

            Label lbl4 = new Label { Text = "Статус:", Location = new Point(450, 20), AutoSize = true };
            cmbStatus = new ComboBox { Location = new Point(450, 40), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "Свободна", "Сдана" });
            cmbStatus.SelectedIndex = 0;

            btnAdd = new Button { Text = "Добавить", Location = new Point(565, 38), Width = 95, Height = 25 };
            btnAdd.Click += btnAdd_Click;

            dgvApartments = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(640, 310),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[] {
                lbl1, txtAddress, lbl2, numRooms, lbl3, txtPrice, lbl4, cmbStatus, btnAdd, dgvApartments
            });
        }

        private void InitDatabase()
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Apartments (
                               Id INTEGER PRIMARY KEY AUTOINCREMENT,
                               Address TEXT NOT NULL,
                               Rooms INTEGER NOT NULL,
                               PricePerMonth REAL NOT NULL,
                               Status TEXT NOT NULL);";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text) ||
                !double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Заполните адрес и корректную стоимость аренды!");
                return;
            }

            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO Apartments (Address, Rooms, PricePerMonth, Status) VALUES (@addr, @rooms, @price, @status)";
                var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                cmd.Parameters.AddWithValue("@rooms", (int)numRooms.Value);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                cmd.ExecuteNonQuery();
            }

            txtAddress.Clear();
            txtPrice.Clear();
            LoadApartments();
        }

        private void LoadApartments()
        {
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                var adapter = new SQLiteDataAdapter("SELECT * FROM Apartments", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvApartments.DataSource = dt;
            }
        }
    }
}
