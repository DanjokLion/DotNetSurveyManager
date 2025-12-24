using System;
using System.Drawing;
using System.Windows.Forms;
using Lab2_AverkievaVar10.Models;
using Lab2_AverkievaVar10.Logic;

namespace Lab2_AverkievaVar10
{
    public partial class Form1 : Form
    {
        private SurveyManager surveyManager;

        // Элементы управления
        private TextBox txtФамилия, txtИмя, txtОтчество, txtВозраст, txtВопрос;
        private ComboBox cmbПол, cmbОбразование, cmbОтвет;
        private Button btnДобавить, btnПоказатьВсех, btnВысшееОбразование, btnВоздержались, btnОчистить, btnТест;
        private ListBox lstРезультаты;
        private Label lblКоличество;

        public Form1()
        {
            InitializeComponent();
            surveyManager = new SurveyManager();
            CreateControls();
        }

        private void CreateControls()
        {
            this.Text = "Опросник - Вариант 10";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Панель ввода данных
            GroupBox gbВвод = new GroupBox
            {
                Text = "Ввод данных опрашиваемого",
                Location = new Point(10, 10),
                Size = new Size(860, 200)
            };

            // Поля ввода
            Label lblФамилия = new Label { Text = "Фамилия:", Location = new Point(10, 25), AutoSize = true };
            txtФамилия = new TextBox { Location = new Point(120, 22), Width = 150 };

            Label lblИмя = new Label { Text = "Имя:", Location = new Point(10, 55), AutoSize = true };
            txtИмя = new TextBox { Location = new Point(120, 52), Width = 150 };

            Label lblОтчество = new Label { Text = "Отчество:", Location = new Point(10, 85), AutoSize = true };
            txtОтчество = new TextBox { Location = new Point(120, 82), Width = 150 };

            Label lblПол = new Label { Text = "Пол:", Location = new Point(300, 25), AutoSize = true };
            cmbПол = new ComboBox { Location = new Point(400, 22), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbПол.Items.AddRange(Enum.GetNames(typeof(Gender)));
            cmbПол.SelectedIndex = 0;

            Label lblВозраст = new Label { Text = "Возраст:", Location = new Point(300, 55), AutoSize = true };
            txtВозраст = new TextBox { Location = new Point(400, 52), Width = 150 };

            Label lblОбразование = new Label { Text = "Образование:", Location = new Point(300, 85), AutoSize = true };
            cmbОбразование = new ComboBox { Location = new Point(400, 82), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbОбразование.Items.AddRange(Enum.GetNames(typeof(Education)));
            cmbОбразование.SelectedIndex = 0;

            Label lblВопрос = new Label { Text = "Текст вопроса:", Location = new Point(10, 120), AutoSize = true };
            txtВопрос = new TextBox { Location = new Point(120, 117), Width = 430, Height = 50, Multiline = true };

            Label lblОтвет = new Label { Text = "Ответ:", Location = new Point(580, 25), AutoSize = true };
            cmbОтвет = new ComboBox { Location = new Point(650, 22), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbОтвет.Items.AddRange(Enum.GetNames(typeof(Answer)));
            cmbОтвет.SelectedIndex = 0;

            btnДобавить = new Button { Text = "Добавить запись", Location = new Point(580, 120), Size = new Size(220, 40) };
            btnДобавить.Click += BtnДобавить_Click;

            gbВвод.Controls.AddRange(new Control[] {
                lblФамилия, txtФамилия, lblИмя, txtИмя, lblОтчество, txtОтчество,
                lblПол, cmbПол, lblВозраст, txtВозраст, lblОбразование, cmbОбразование,
                lblВопрос, txtВопрос, lblОтвет, cmbОтвет, btnДобавить
            });

            // Панель управления
            GroupBox gbУправление = new GroupBox
            {
                Text = "Управление",
                Location = new Point(10, 220),
                Size = new Size(860, 80)
            };

            btnПоказатьВсех = new Button { Text = "Показать всех", Location = new Point(10, 25), Size = new Size(130, 40) };
            btnПоказатьВсех.Click += BtnПоказатьВсех_Click;

            btnВысшееОбразование = new Button { Text = "С высшим образованием", Location = new Point(150, 25), Size = new Size(170, 40) };
            btnВысшееОбразование.Click += BtnВысшееОбразование_Click;

            btnВоздержались = new Button { Text = "Воздержались", Location = new Point(330, 25), Size = new Size(130, 40) };
            btnВоздержались.Click += BtnВоздержались_Click;

            btnТест = new Button { Text = "Тестовые данные", Location = new Point(470, 25), Size = new Size(200, 40) };
            btnТест.Click += BtnТест_Click;

            btnОчистить = new Button { Text = "Очистить", Location = new Point(680, 25), Size = new Size(130, 40) };
            btnОчистить.Click += BtnОчистить_Click;

            gbУправление.Controls.AddRange(new Control[] {
                btnПоказатьВсех, btnВысшееОбразование, btnВоздержались, btnТест, btnОчистить
            });

            // Результаты
            GroupBox gbРезультаты = new GroupBox
            {
                Text = "Результаты",
                Location = new Point(10, 310),
                Size = new Size(860, 280)
            };

            lstРезультаты = new ListBox { Location = new Point(10, 25), Size = new Size(835, 220) };

            lblКоличество = new Label
            {
                Text = "Всего записей: 0",
                Location = new Point(10, 250),
                AutoSize = true,
                Font = new Font(this.Font, FontStyle.Bold)
            };

            gbРезультаты.Controls.AddRange(new Control[] { lstРезультаты, lblКоличество });

            // Добавление на форму
            this.Controls.AddRange(new Control[] { gbВвод, gbУправление, gbРезультаты });
        }

        private void BtnДобавить_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtФамилия.Text) ||
                    string.IsNullOrWhiteSpace(txtИмя.Text) ||
                    string.IsNullOrWhiteSpace(txtВопрос.Text))
                {
                    MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Вопрос",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtВозраст.Text, out int возраст) || возраст < 1 || возраст > 120)
                {
                    MessageBox.Show("Введите корректный возраст (1-120)",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Respondent respondent = new Respondent(
                    txtФамилия.Text.Trim(),
                    txtИмя.Text.Trim(),
                    txtОтчество.Text.Trim(),
                    (Gender)cmbПол.SelectedIndex,
                    возраст,
                    (Education)cmbОбразование.SelectedIndex
                );

                SurveyRecord record = new SurveyRecord(
                    respondent,
                    txtВопрос.Text.Trim(),
                    (Answer)cmbОтвет.SelectedIndex
                );

                surveyManager.AddRecord(record);
                UpdateCount();
                ClearInputFields();
                MessageBox.Show("Запись успешно добавлена!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnПоказатьВсех_Click(object sender, EventArgs e)
        {
            DisplayRecords(surveyManager.GetAllRecords(), "Все опрошенные");
        }

        private void BtnВысшееОбразование_Click(object sender, EventArgs e)
        {
            DisplayRecords(surveyManager.GetRecordsWithHigherEducation(),
                         "Опрошенные с высшим образованием");
        }

        private void BtnВоздержались_Click(object sender, EventArgs e)
        {
            DisplayRecords(surveyManager.GetAbstainedRecords(),
                         "Опрошенные, которые воздержались");
        }

        private void BtnТест_Click(object sender, EventArgs e)
        {
            surveyManager.FillTestData();
            UpdateCount();
            MessageBox.Show("Тестовые данные загружены!", "Успех",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnОчистить_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить все данные?",
                              "Подтверждение", MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                surveyManager.Clear();
                lstРезультаты.Items.Clear();
                UpdateCount();
            }
        }

        private void DisplayRecords(System.Collections.Generic.List<SurveyRecord> records, string title)
        {
            lstРезультаты.Items.Clear();
            lstРезультаты.Items.Add($"=== {title} ({records.Count}) ===");
            lstРезультаты.Items.Add("");

            foreach (var record in records)
            {
                lstРезультаты.Items.Add(record.ToString());
                lstРезультаты.Items.Add($"   Пол: {record.Опрашиваемый.Пол}, " +
                                       $"Возраст: {record.Опрашиваемый.Возраст}, " +
                                       $"Образование: {record.Опрашиваемый.Образование}");
                lstРезультаты.Items.Add("");
            }
        }

        private void ClearInputFields()
        {
            txtФамилия.Clear();
            txtИмя.Clear();
            txtОтчество.Clear();
            txtВозраст.Clear();
            txtВопрос.Clear();
            cmbПол.SelectedIndex = 0;
            cmbОбразование.SelectedIndex = 0;
            cmbОтвет.SelectedIndex = 0;
        }

        private void UpdateCount()
        {
            lblКоличество.Text = $"Всего записей: {surveyManager.Count}";
        }
    }
}