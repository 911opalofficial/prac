using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace v2
{
    public partial class Form1 : Form
    {
        private string connString = "Data Source=rentals.db;Version=3;";
        private bool isAdmin = false;

        // Панель авторизации
        private Panel pnlLogin;
        private TextBox txtLogin, txtPassword;
        private Button btnLogin;

        // Основной интерфейс
        private TextBox txtAddress, txtPrice, txtYears, txtTax, txtOccupancy;
        private NumericUpDown numRooms;
        private ComboBox cmbStatus;
        private Button btnAdd, btnExperiment;
        private DataGridView dgvApartments;
        private ListBox lstResults;

        public Form1()
        {
            InitializeComponent();
            InitDatabase();
            BuildLoginInterface();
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
                               Status TEXT NOT NULL);
                               CREATE TABLE IF NOT EXISTS Users (
                               Id INTEGER PRIMARY KEY, Login TEXT, Password TEXT);
                               INSERT OR IGNORE INTO Users (Id, Login, Password) VALUES (1, 'admin', '1234');";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        private void BuildLoginInterface()
        {
            this.Text = "Авторизация — Система аренды квартир (Версия 2.0)";
            this.Size = new Size(350, 230);
            this.StartPosition = FormStartPosition.CenterScreen;

            pnlLogin = new Panel { Dock = DockStyle.Fill };
            Label lblTitle = new Label { Text = "Авторизация в системе", Location = new Point(80, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            Label lblL = new Label { Text = "Логин:", Location = new Point(40, 60), AutoSize = true };
            txtLogin = new TextBox { Location = new Point(110, 57), Width = 170 };
            Label lblP = new Label { Text = "Пароль:", Location = new Point(40, 95), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(110, 92), Width = 170, PasswordChar = '*' };
            btnLogin = new Button { Text = "Войти", Location = new Point(110, 130), Width = 170, Height = 30 };
            btnLogin.Click += btnLogin_Click;

            pnlLogin.Controls.AddRange(new Control[] { lblTitle, lblL, txtLogin, lblP, txtPassword, btnLogin });
            this.Controls.Add(pnlLogin);
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Login=@l AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                isAdmin = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }

            this.Controls.Remove(pnlLogin);
            BuildMainInterface();
            LoadApartments();
        }

        private void BuildMainInterface()
        {
            string roleTitle = isAdmin ? "Администратор" : "Пользователь";
            this.Text = $"Система аренды квартир — Версия 2.0 [Режим: {roleTitle}]";
            this.Size = new Size(760, 620);
            this.CenterToScreen();

            Label lbl1 = new Label { Text = "Адрес:", Location = new Point(20, 15), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(20, 35), Width = 220, Enabled = isAdmin };

            Label lbl2 = new Label { Text = "Комнат:", Location = new Point(255, 15), AutoSize = true };
            numRooms = new NumericUpDown { Location = new Point(255, 35), Width = 60, Minimum = 1, Maximum = 10, Value = 1, Enabled = isAdmin };

            Label lbl3 = new Label { Text = "Цена (руб./мес.):", Location = new Point(330, 15), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(330, 35), Width = 110, Enabled = isAdmin };

            Label lbl4 = new Label { Text = "Статус:", Location = new Point(455, 15), AutoSize = true };
            cmbStatus = new ComboBox { Location = new Point(455, 35), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = isAdmin };
            cmbStatus.Items.AddRange(new string[] { "Свободна", "Сдана" });
            cmbStatus.SelectedIndex = 0;

            btnAdd = new Button { Text = isAdmin ? "Добавить" : "Только для админа", Location = new Point(580, 33), Width = 140, Height = 25, Enabled = isAdmin };
            btnAdd.Click += btnAdd_Click;

            dgvApartments = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(700, 220),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            GroupBox grpExp = new GroupBox { Text = "Вычислительный эксперимент: Прогноз доходности выбранной квартиры", Location = new Point(20, 305), Size = new Size(700, 260) };

            Label lblY = new Label { Text = "Срок (лет):", Location = new Point(15, 25), AutoSize = true };
            txtYears = new TextBox { Location = new Point(15, 45), Width = 90, Text = "5" };

            Label lblT = new Label { Text = "Налог (%):", Location = new Point(125, 25), AutoSize = true };
            txtTax = new TextBox { Location = new Point(125, 45), Width = 90, Text = "4" };

            Label lblO = new Label { Text = "Заполняемость (%):", Location = new Point(235, 25), AutoSize = true };
            txtOccupancy = new TextBox { Location = new Point(235, 45), Width = 110, Text = "90" };

            btnExperiment = new Button { Text = "Запустить эксперимент", Location = new Point(370, 43), Width = 180, Height = 25 };
            btnExperiment.Click += btnExperiment_Click;

            lstResults = new ListBox { Location = new Point(15, 80), Size = new Size(670, 165) };

            grpExp.Controls.AddRange(new Control[] { lblY, txtYears, lblT, txtTax, lblO, txtOccupancy, btnExperiment, lstResults });
            this.Controls.AddRange(new Control[] { lbl1, txtAddress, lbl2, numRooms, lbl3, txtPrice, lbl4, cmbStatus, btnAdd, dgvApartments, grpExp });
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text) || !double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Заполните адрес и корректную стоимость аренды!");
                return;
            }
            using (var conn = new SQLiteConnection(connString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("INSERT INTO Apartments (Address, Rooms, PricePerMonth, Status) VALUES (@addr, @rooms, @price, @status)", conn);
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

        private void btnExperiment_Click(object sender, EventArgs e)
        {
            lstResults.Items.Clear();
            if (dgvApartments.CurrentRow == null)
            {
                MessageBox.Show("Выберите квартиру в таблице выше!");
                return;
            }

            double rentPrice = Convert.ToDouble(dgvApartments.CurrentRow.Cells["PricePerMonth"].Value);
            string address = dgvApartments.CurrentRow.Cells["Address"].Value.ToString();

            if (!int.TryParse(txtYears.Text, out int years) ||
                !double.TryParse(txtTax.Text, out double taxPercent) ||
                !double.TryParse(txtOccupancy.Text, out double occupancyPercent))
            {
                MessageBox.Show("Введите корректные числовые параметры!");
                return;
            }

            double totalProfit = 0;
            double occupancyFactor = occupancyPercent / 100.0;
            double taxFactor = 1.0 - (taxPercent / 100.0);

            lstResults.Items.Add($"Объект: {address} | Базовая аренда: {rentPrice:F2} руб./мес. (индексация 5% в год)");

            // Вычислительный эксперимент (поставьте Breakpoint на следующей строке внутри цикла для отладки)
            for (int year = 1; year <= years; year++)
            {
                double currentRent = rentPrice * Math.Pow(1.05, year - 1);
                double yearlyNetIncome = (currentRent * 12 * occupancyFactor) * taxFactor;
                totalProfit += yearlyNetIncome;

                lstResults.Items.Add($"Год {year}: аренда = {currentRent:F2} руб./мес. | Чистый доход за год = {yearlyNetIncome:F2} руб. | Накоплено = {totalProfit:F2} руб.");
            }
        }
    }
}
