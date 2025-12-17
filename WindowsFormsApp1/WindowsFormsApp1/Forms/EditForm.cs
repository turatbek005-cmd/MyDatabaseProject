using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using WindowsFormsApp1.Utils;
using System.Globalization;

namespace WindowsFormsApp1
{
    public class CbItem
    {
        public string Text { get; set; }
        public object Value { get; set; }
        public override string ToString() { return Text; }
    }

    public class EditForm : Form
    {
        private string _tableName;
        private string _id;
        private Button btnSave;
        private Button btnCancel;
        private FlowLayoutPanel panel;

        // Поля ввода
        private TextBox txtMasterName;
        private TextBox txtCarNum;
        private TextBox txtCarMark;
        private TextBox txtCarColor;
        private CheckBox chkIsForeign;
        private TextBox txtServiceName;
        private NumericUpDown numCostOur;
        private NumericUpDown numCostForeign;

        // --- НОВЫЕ ПОЛЯ ДАТЫ  ---
        private NumericUpDown numDay;   // День
        private ComboBox cmbMonth;      // Месяц
        private NumericUpDown numYear;  // Год

        private ComboBox cmbMaster;
        private ComboBox cmbCar;
        private ComboBox cmbService;

        public EditForm(string tableName, string id)
        {
            _tableName = tableName;
            _id = id;
            InitializeCustomComponent();
            LoadFields();

            if (_id != null)
                LoadValues();
            else
                SetDefaults();
        }

        private void InitializeCustomComponent()
        {
            this.Text = _id == null ? "Добавление" : "Редактирование";
            this.Size = new Size(450, 500); // Чуть шире для даты
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 400, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10) };

            btnSave = new Button { Text = "Сохранить", DialogResult = DialogResult.None, Top = 410, Left = 100, Width = 100, BackColor = Color.LightGreen };
            btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Top = 410, Left = 220, Width = 100 };

            btnSave.Click += BtnSave_Click;

            this.Controls.Add(panel);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void LoadFields()
        {
            if (_tableName.Contains("Мастера"))
            {
                AddLabel("ФИО Мастера:");
                txtMasterName = new TextBox { Width = 350 };
                panel.Controls.Add(txtMasterName);
            }
            else if (_tableName.Contains("Автомобили"))
            {
                AddLabel("Гос. номер:");
                txtCarNum = new TextBox { Width = 350 };
                panel.Controls.Add(txtCarNum);

                AddLabel("Марка:");
                txtCarMark = new TextBox { Width = 350 };
                panel.Controls.Add(txtCarMark);

                AddLabel("Цвет:");
                txtCarColor = new TextBox { Width = 350 };
                panel.Controls.Add(txtCarColor);

                chkIsForeign = new CheckBox { Text = "Иномарка", Width = 350, Margin = new Padding(0, 10, 0, 0) };
                panel.Controls.Add(chkIsForeign);
            }
            else if (_tableName.Contains("Услуги"))
            {
                AddLabel("Название услуги:");
                txtServiceName = new TextBox { Width = 350 };
                panel.Controls.Add(txtServiceName);

                AddLabel("Цена (Отечеств.):");
                numCostOur = new NumericUpDown { Maximum = 1000000, Width = 350, DecimalPlaces = 2 };
                panel.Controls.Add(numCostOur);

                AddLabel("Цена (Иномарка):");
                numCostForeign = new NumericUpDown { Maximum = 1000000, Width = 350, DecimalPlaces = 2 };
                panel.Controls.Add(numCostForeign);
            }
            else if (_tableName.Contains("Работы"))
            {
                AddLabel("Дата работы (День / Месяц / Год):");

                // === ДЕЛАЕМ ПАНЕЛЬ ДЛЯ ТРЕХ ПОЛЕЙ ===
                FlowLayoutPanel datePanel = new FlowLayoutPanel
                {
                    Width = 360,
                    Height = 35,
                    FlowDirection = FlowDirection.LeftToRight,
                    Margin = new Padding(0)
                };

                // 1. ДЕНЬ (число)
                numDay = new NumericUpDown { Minimum = 1, Maximum = 31, Width = 60 };

                // 2. МЕСЯЦ (список)
                cmbMonth = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
                string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
                cmbMonth.Items.AddRange(months);

                // 3. ГОД (число)
                numYear = new NumericUpDown { Minimum = 2000, Maximum = 2100, Width = 80 };

                datePanel.Controls.Add(numDay);
                datePanel.Controls.Add(cmbMonth);
                datePanel.Controls.Add(numYear);
                panel.Controls.Add(datePanel);

                AddLabel("Мастер:");
                cmbMaster = CreateCombo("SELECT id, name FROM masters");
                panel.Controls.Add(cmbMaster);

                AddLabel("Автомобиль:");
                cmbCar = CreateCombo("SELECT id, num || ' - ' || mark FROM cars");
                panel.Controls.Add(cmbCar);

                AddLabel("Услуга:");
                cmbService = CreateCombo("SELECT id, name FROM services");
                panel.Controls.Add(cmbService);
            }
        }

        private void SetDefaults()
        {
            // Ставим текущую дату по умолчанию
            if (numDay != null)
            {
                DateTime now = DateTime.Now;
                numDay.Value = now.Day;
                cmbMonth.SelectedIndex = now.Month - 1; // Месяцы в комбобоксе начинаются с 0
                numYear.Value = now.Year;
            }
        }

        private void LoadValues()
        {
            try
            {
                string dbTable = GetDbTableName();
                DataTable dt = DbHelper.Query($"SELECT * FROM {dbTable} WHERE id = " + _id);
                if (dt.Rows.Count == 0) return;
                DataRow row = dt.Rows[0];

                if (_tableName.Contains("Мастера"))
                {
                    txtMasterName.Text = row["name"].ToString();
                }
                else if (_tableName.Contains("Автомобили"))
                {
                    txtCarNum.Text = row["num"].ToString();
                    txtCarMark.Text = row["mark"].ToString();
                    txtCarColor.Text = row["color"].ToString();
                    chkIsForeign.Checked = (bool)row["is_foreign"];
                }
                else if (_tableName.Contains("Услуги"))
                {
                    txtServiceName.Text = row["name"].ToString();
                    numCostOur.Value = Convert.ToDecimal(row["cost_our"]);
                    numCostForeign.Value = Convert.ToDecimal(row["cost_foreign"]);
                }
                else if (_tableName.Contains("Работы"))
                {
                    // Разбираем дату из базы на День, Месяц, Год
                    DateTime d = Convert.ToDateTime(row["date_work"]);
                    numDay.Value = d.Day;
                    cmbMonth.SelectedIndex = d.Month - 1; // Индексы 0..11
                    numYear.Value = d.Year;

                    SetComboValue(cmbMaster, row["master_id"]);
                    SetComboValue(cmbCar, row["car_id"]);
                    SetComboValue(cmbService, row["service_id"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "";

                if (_tableName.Contains("Мастера"))
                {
                    if (string.IsNullOrWhiteSpace(txtMasterName.Text)) throw new Exception("Введите имя мастера");
                    if (_id == null)
                        sql = $"INSERT INTO masters (name) VALUES ('{txtMasterName.Text}')";
                    else
                        sql = $"UPDATE masters SET name = '{txtMasterName.Text}' WHERE id = {_id}";
                }
                else if (_tableName.Contains("Автомобили"))
                {
                    if (string.IsNullOrWhiteSpace(txtCarNum.Text)) throw new Exception("Введите номер авто");
                    if (_id == null)
                        sql = $"INSERT INTO cars (num, mark, color, is_foreign) VALUES ('{txtCarNum.Text}', '{txtCarMark.Text}', '{txtCarColor.Text}', {chkIsForeign.Checked})";
                    else
                        sql = $"UPDATE cars SET num='{txtCarNum.Text}', mark='{txtCarMark.Text}', color='{txtCarColor.Text}', is_foreign={chkIsForeign.Checked} WHERE id={_id}";
                }
                else if (_tableName.Contains("Услуги"))
                {
                    if (string.IsNullOrWhiteSpace(txtServiceName.Text)) throw new Exception("Введите название услуги");
                    string p1 = numCostOur.Value.ToString().Replace(',', '.');
                    string p2 = numCostForeign.Value.ToString().Replace(',', '.');
                    if (_id == null)
                        sql = $"INSERT INTO services (name, cost_our, cost_foreign) VALUES ('{txtServiceName.Text}', {p1}, {p2})";
                    else
                        sql = $"UPDATE services SET name='{txtServiceName.Text}', cost_our={p1}, cost_foreign={p2} WHERE id={_id}";
                }
                else if (_tableName.Contains("Работы"))
                {
                    if (cmbMaster.SelectedItem == null || cmbCar.SelectedItem == null || cmbService.SelectedItem == null)
                        throw new Exception("Выберите значения во всех выпадающих списках");

                    // === СОБИРАЕМ ДАТУ ИЗ ТРЕХ ПОЛЕЙ ===
                    int day = (int)numDay.Value;
                    int month = cmbMonth.SelectedIndex + 1; // +1 потому что индексы с 0
                    int year = (int)numYear.Value;

                    // Проверка на корректность (например, чтобы не было 31 февраля)
                    try
                    {
                        DateTime check = new DateTime(year, month, day);
                    }
                    catch
                    {
                        throw new Exception("Такой даты не существует! Проверьте число и месяц.");
                    }

                    string dateStr = $"{year}-{month}-{day}"; // Формат YYYY-MM-DD

                    var mId = ((CbItem)cmbMaster.SelectedItem).Value;
                    var cId = ((CbItem)cmbCar.SelectedItem).Value;
                    var sId = ((CbItem)cmbService.SelectedItem).Value;

                    if (_id == null)
                        sql = $"INSERT INTO works (date_work, master_id, car_id, service_id) VALUES ('{dateStr}', {mId}, {cId}, {sId})";
                    else
                        sql = $"UPDATE works SET date_work='{dateStr}', master_id={mId}, car_id={cId}, service_id={sId} WHERE id={_id}";
                }

                DbHelper.Execute(sql);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        // --- Вспомогательные методы ---
        private string GetDbTableName()
        {
            if (_tableName.Contains("Работы")) return "works";
            if (_tableName.Contains("Автомобили")) return "cars";
            if (_tableName.Contains("Мастера")) return "masters";
            if (_tableName.Contains("Услуги")) return "services";
            return "";
        }

        private void AddLabel(string text)
        {
            panel.Controls.Add(new Label { Text = text, AutoSize = true, Margin = new Padding(0, 10, 0, 0), Font = new Font("Arial", 9, FontStyle.Bold) });
        }

        private ComboBox CreateCombo(string query)
        {
            ComboBox cb = new ComboBox { Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
            try
            {
                DataTable dt = DbHelper.Query(query);
                foreach (DataRow row in dt.Rows)
                {
                    cb.Items.Add(new CbItem { Value = row[0], Text = row[1].ToString() });
                }
                if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            }
            catch { }
            return cb;
        }

        private void SetComboValue(ComboBox cb, object value)
        {
            foreach (CbItem item in cb.Items)
            {
                if (item.Value.ToString() == value.ToString())
                {
                    cb.SelectedItem = item;
                    break;
                }
            }
        }
    }
}