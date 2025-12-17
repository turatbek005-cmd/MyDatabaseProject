using System;
using System.Data;
using System.Drawing;
using System.IO; // Нужно для сохранения файлов
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp1.Utils;

namespace WindowsFormsApp1
{
    public class ReportForm : Form
    {
        private Button btnMasterReport;
        private Button btnCarReport;
        private Button btnClose;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ReportForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "ReportForm";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.ResumeLayout(false);

        }

        // --- ЛОГИКА ОТЧЕТА 1 (Мастера) ---
        private void BtnMasterReport_Click(object sender, EventArgs e)
        {
            // SQL запрос: Считаем сумму работ для каждого мастера
            // Используем COALESCE, чтобы если работ нет, выводил 0, а не пустоту
            string sql = @"
                SELECT 
                    m.name AS ""ФИО Мастера"", 
                    COUNT(w.id) AS ""Кол-во работ"",
                    COALESCE(SUM(
                        CASE WHEN c.is_foreign THEN s.cost_foreign ELSE s.cost_our END
                    ), 0) AS ""Общая выручка""
                FROM masters m
                LEFT JOIN works w ON m.id = w.master_id
                LEFT JOIN services s ON w.service_id = s.id
                LEFT JOIN cars c ON w.car_id = c.id
                GROUP BY m.id, m.name
                ORDER BY ""Общая выручка"" DESC";

            SaveReport(sql, "Otchet_Mastera.csv");
        }

        // --- ЛОГИКА ОТЧЕТА 2 (Автомобили) ---
        private void BtnCarReport_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT 
                    num AS ""Гос. Номер"", 
                    mark AS ""Марка"", 
                    color AS ""Цвет"", 
                    CASE WHEN is_foreign THEN 'Иномарка' ELSE 'Отечественная' END AS ""Тип""
                FROM cars
                ORDER BY mark";

            SaveReport(sql, "Otchet_Avto.csv");
        }

        // --- ОБЩАЯ ФУНКЦИЯ СОХРАНЕНИЯ В ФАЙЛ ---
        private void SaveReport(string sql, string defaultFileName)
        {
            try
            {
                DataTable dt = DbHelper.Query(sql);

                // Открываем диалог сохранения файла
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel CSV (*.csv)|*.csv|Text file (*.txt)|*.txt";
                sfd.FileName = defaultFileName;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // 1. Записываем заголовки столбцов
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sb.Append(dt.Columns[i].ColumnName);
                        if (i < dt.Columns.Count - 1) sb.Append(";"); // Разделитель точка с запятой
                    }
                    sb.AppendLine();

                    // 2. Записываем данные
                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            sb.Append(row[i].ToString());
                            if (i < dt.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    // Сохраняем файл (кодировка 1251 нужна, чтобы Excel понимал русский язык)
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.GetEncoding(1251));

                    MessageBox.Show("Отчет успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании отчета: " + ex.Message);
            }
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

        }
    }
}