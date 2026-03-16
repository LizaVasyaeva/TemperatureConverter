using System;
using System.Drawing;
using System.Windows.Forms;

namespace TemperatureConverter
{
    public partial class Form1 : Form
    {
        // Элементы управления
        private Label titleLabel;
        private Label inputLabel;
        private TextBox inputTextBox;
        private Label resultLabel;
        private Button toFahrenheitButton;
        private Button toCelsiusButton;
        private Button clearButton;
        private Label formulaLabel;
        private GroupBox converterGroupBox;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Настройка формы
            this.Text = "Термометр";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(220, 240, 255); // Светло-голубой фон

            // Заголовок
            titleLabel = new Label
            {
                Text = " ТЕРМОМЕТР ",
                Location = new Point(120, 20),
                Size = new Size(200, 40),
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkBlue,
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Метка для поля ввода
            inputLabel = new Label
            {
                Text = "Введите температуру:",
                Location = new Point(50, 80),
                Size = new Size(150, 25),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            // Поле ввода температуры
            inputTextBox = new TextBox
            {
                Location = new Point(210, 80),
                Size = new Size(150, 25),
                Font = new Font("Arial", 12),
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Группа для кнопок конвертации
            converterGroupBox = new GroupBox
            {
                Text = " Выберите направление конвертации ",
                Location = new Point(50, 120),
                Size = new Size(340, 100),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 240, 250)
            };

            // Кнопка конвертации в Фаренгейты
            toFahrenheitButton = new Button
            {
                Text = "°C → °F",
                Location = new Point(20, 30),
                Size = new Size(140, 40),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black
            };
            toFahrenheitButton.Click += ToFahrenheitButton_Click;

            // Кнопка конвертации в Цельсии
            toCelsiusButton = new Button
            {
                Text = "°F → °C",
                Location = new Point(180, 30),
                Size = new Size(140, 40),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black
            };
            toCelsiusButton.Click += ToCelsiusButton_Click;

            // Добавляем кнопки в группу
            converterGroupBox.Controls.Add(toFahrenheitButton);
            converterGroupBox.Controls.Add(toCelsiusButton);

            // Формулы конвертации
            formulaLabel = new Label
            {
                Text = "Формулы:\n°F = °C × 9/5 + 32\n°C = (°F - 32) × 5/9",
                Location = new Point(50, 230),
                Size = new Size(200, 60),
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.DarkGreen,
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Кнопка очистки
            clearButton = new Button
            {
                Text = "Очистить",
                Location = new Point(280, 245),
                Size = new Size(100, 30),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            clearButton.Click += ClearButton_Click;

            // Метка для результата
            resultLabel = new Label
            {
                Text = "РЕЗУЛЬТАТ: ---",
                Location = new Point(50, 290),
                Size = new Size(340, 40),
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[] {
                titleLabel,
                inputLabel,
                inputTextBox,
                converterGroupBox,
                formulaLabel,
                clearButton,
                resultLabel
            });
        }

        // МЕТОД 1: Конвертация из Цельсия в Фаренгейт
        private double CelsiusToFahrenheit(double celsius)
        {
            // Формула: °F = °C × 9/5 + 32
            return celsius * 9 / 5 + 32;
        }

        // МЕТОД 2: Конвертация из Фаренгейта в Цельсий
        private double FahrenheitToCelsius(double fahrenheit)
        {
            // Формула: °C = (°F - 32) × 5/9
            return (fahrenheit - 32) * 5 / 9;
        }

        // МЕТОД 3: Форматирование результата с округлением
        private string FormatResult(double value, string fromUnit, string toUnit)
        {
            return $"{value:F2} {toUnit}";
        }

        // Обработчик кнопки "Цельсий → Фаренгейт"
        private void ToFahrenheitButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка на пустое поле
                if (string.IsNullOrWhiteSpace(inputTextBox.Text))
                {
                    MessageBox.Show("Введите температуру!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсинг введенного значения
                if (double.TryParse(inputTextBox.Text, out double celsius))
                {
                    // Вызов метода конвертации
                    double fahrenheit = CelsiusToFahrenheit(celsius);

                    // Форматирование результата
                    string result = FormatResult(fahrenheit, "°C", "°F");

                    // Вывод результата
                    resultLabel.Text = $"{celsius:F1}°C = {fahrenheit:F1}°F";
                    resultLabel.BackColor = Color.LightCoral;

                }
                else
                {
                    MessageBox.Show("Введите корректное число!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик кнопки "Фаренгейт → Цельсий"
        private void ToCelsiusButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка на пустое поле
                if (string.IsNullOrWhiteSpace(inputTextBox.Text))
                {
                    MessageBox.Show("Введите температуру!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсинг введенного значения
                if (double.TryParse(inputTextBox.Text, out double fahrenheit))
                {
                    // Вызов метода конвертации
                    double celsius = FahrenheitToCelsius(fahrenheit);

                    // Вывод результата
                    resultLabel.Text = $"{fahrenheit:F1}°F = {celsius:F1}°C";
                    resultLabel.BackColor = Color.LightBlue;

                }
                else
                {
                    MessageBox.Show("Введите корректное число!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Обработчик кнопки очистки
        private void ClearButton_Click(object sender, EventArgs e)
        {
            inputTextBox.Clear();
            resultLabel.Text = "РЕЗУЛЬТАТ: ---";
            resultLabel.BackColor = Color.White;
            this.Text = "Термометр";
        }

        // Обработчик нажатия Enter в поле ввода
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && inputTextBox.Focused)
            {
                // Если нажат Enter, фокусируемся на первой кнопке
                toFahrenheitButton.Focus();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
