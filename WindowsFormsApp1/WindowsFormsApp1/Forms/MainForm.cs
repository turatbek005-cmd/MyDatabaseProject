using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public partial class MainForm : Form
    {
        private DataGridView grid;
        private ComboBox cmbTables;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnReport; // Кнопка отчетов
        private Label lblUser;

        // Компонент для сортировки
        private BindingSource bindingSource = new BindingSource();

        public MainForm()
        {
            SetupLayout();
            LoadData();
        }

        private void SetupLayout()
        {
            this.Text = "Автосервис - Главная";
            this.Size = new System.Drawing.Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- 1. ВЕРХНЯЯ ПАНЕЛЬ (Меню) ---
            int panelHeight = 80;
            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = panelHeight,
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(topPanel);

            // Метка и выбор раздела
            Label lblTable = new Label { Text = "Раздел:", Top = 15, Left = 10, AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };

            cmbTables = new ComboBox { Top = 35, Left = 10, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTables.Items.Add("Работы (Журнал)");
            cmbTables.Items.Add("Автомобили");
            cmbTables.Items.Add("Мастера");
            cmbTables.Items.Add("Услуги");
            cmbTables.SelectedIndex = 0;
            cmbTables.SelectedIndexChanged += (s, e) => LoadData();

            topPanel.Controls.Add(lblTable);
            topPanel.Controls.Add(cmbTables);

            // --- КНОПКИ ---
            // Стиль кнопок
            int btnY = 34;
            int btnH = 30;
            int btnW = 100;

            btnAdd = new Button { Text = "Добавить", Top = btnY, Left = 230, Width = btnW, Height = btnH, BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
            btnEdit = new Button { Text = "Изменить", Top = btnY, Left = 340, Width = btnW, Height = btnH, BackColor = Color.LightYellow, FlatStyle = FlatStyle.Flat };
            btnDelete = new Button { Text = "Удалить", Top = btnY, Left = 450, Width = btnW, Height = btnH, BackColor = Color.LightCoral, FlatStyle = FlatStyle.Flat };
            btnRefresh = new Button { Text = "Обновить", Top = btnY, Left = 560, Width = btnW, Height = btnH, BackColor = Color.White, FlatStyle = FlatStyle.Flat };

            // КНОПКА ОТЧЕТОВ
            btnReport = new Button { Text = "ОТЧЕТЫ", Top = btnY, Left = 670, Width = btnW, Height = btnH, BackColor = Color.LightBlue, FlatStyle = FlatStyle.Flat };

            // Привязка событий
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            // Открытие формы отчетов
            btnReport.Click += (s, e) => {
                try
                {
                    new ReportForm().ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка открытия отчетов (проверьте, создан ли файл ReportForm.cs):\n" + ex.Message);
                }
            };

            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);
            topPanel.Controls.Add(btnRefresh);
            topPanel.Controls.Add(btnReport);

            // Информация о пользователе
            lblUser = new Label
            {
                Text = $"Пользователь: {UserSession.Username} ({UserSession.Role})",
                Top = 15,
                AutoSize = true,
                ForeColor = Color.DarkBlue,
            };
            lblUser.Left = this.ClientSize.Width - 250;
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            topPanel.Controls.Add(lblUser);

            // Скрываем кнопки редактирования для обычного юзера
            if (UserSession.Role != "admin")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }

            // --- 2. ТАБЛИЦА (GRID) ---
            grid = new DataGridView
            {
                Dock = DockStyle.None, // Отключаем авто-стыковку
                Location = new Point(0, panelHeight), // Ставим ровно ПОД панелью
                Size = new Size(this.ClientSize.Width, this.ClientSize.Height - panelHeight), // Занимаем остальное место
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,

                ColumnHeadersVisible = true,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                ColumnHeadersHeight = 40,
                AllowUserToOrderColumns = true // Разрешаем двигать колонки
            };

            // Настройка стилей шапки (Серый фон, Жирный шрифт)
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.RowHeadersVisible = false;

            this.Controls.Add(grid);
        }

        private void LoadData()
        {
            if (cmbTables.SelectedItem == null) return;
            string tableName = cmbTables.SelectedItem.ToString();
            string sql = "";

            try
            {
                switch (tableName)
                {
                    case "Работы (Журнал)":
                        sql = @"
                            SELECT 
                                w.id, 
                                w.date_work AS ""Дата работы"", 
                                m.name AS ""Мастер"", 
                                c.num AS ""Гос. номер"", 
                                c.mark AS ""Автомобиль"", 
                                s.name AS ""Услуга""
                            FROM works w
                            JOIN masters m ON w.master_id = m.id
                            JOIN cars c ON w.car_id = c.id
                            JOIN services s ON w.service_id = s.id
                            ORDER BY w.date_work DESC";
                        break;

                    case "Автомобили":
                        sql = @"
                            SELECT 
                                id, 
                                num AS ""Гос. номер"", 
                                mark AS ""Марка"", 
                                color AS ""Цвет"", 
                                CASE WHEN is_foreign THEN 'Иномарка' ELSE 'Отечественная' END AS ""Тип авто""
                            FROM cars 
                            ORDER BY id";
                        break;

                    case "Мастера":
                        sql = @"SELECT id, name AS ""ФИО Мастера"" FROM masters ORDER BY id";
                        break;

                    case "Услуги":
                        sql = @"
                            SELECT 
                                id, 
                                name AS ""Название услуги"", 
                                cost_our AS ""Цена (Отеч.)"", 
                                cost_foreign AS ""Цена (Ином.)"" 
                            FROM services 
                            ORDER BY id";
                        break;
                }

                DataTable dt = DbHelper.Query(sql);

                // Загружаем данные через BindingSource для работы сортировки
                bindingSource.DataSource = dt;
                grid.DataSource = bindingSource;

                // Скрываем ID
                if (grid.Columns["id"] != null)
                    grid.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        // --- КНОПКИ ДЕЙСТВИЙ ---

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string tableName = cmbTables.SelectedItem.ToString();
            EditForm form = new EditForm(tableName, null); // null = новая запись
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для изменения.");
                return;
            }

            string tableName = cmbTables.SelectedItem.ToString();
            string id = grid.SelectedRows[0].Cells["id"].Value.ToString();

            EditForm form = new EditForm(tableName, id); // id = редактирование
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            if (MessageBox.Show("Вы точно хотите удалить эту запись?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    string selection = cmbTables.SelectedItem.ToString();
                    string dbTable = "";
                    if (selection.Contains("Работы")) dbTable = "works";
                    else if (selection.Contains("Автомобили")) dbTable = "cars";
                    else if (selection.Contains("Мастера")) dbTable = "masters";
                    else if (selection.Contains("Услуги")) dbTable = "services";

                    string id = grid.SelectedRows[0].Cells["id"].Value.ToString();
                    DbHelper.Execute($"DELETE FROM {dbTable} WHERE id = {id}");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}