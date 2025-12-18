using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScientificCalculator
{
    public class MainForm : Form
    {
        private TextBox display;
        private string currentInput = "";
        private double result = 0;
        private string operation = "";
        private bool newOperation = true;
        private bool isRadians = true;

        public MainForm()
        {
            this.Text = "Calculator";
            this.Size = new Size(600, 700); // Увеличил размер формы
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;

            CreateDisplay();
            CreateButtons();
            CreateModePanel();
        }

        private void CreateDisplay()
        {
            display = new TextBox
            {
                Location = new Point(20, 20),
                Size = new Size(540, 70),
                Font = new Font("Arial", 24, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                Text = "0",
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            this.Controls.Add(display);
        }

        private void CreateModePanel()
        {
            GroupBox modeGroup = new GroupBox
            {
                Text = "Angle Mode",
                Location = new Point(20, 100),
                Size = new Size(540, 50),
                Font = new Font("Arial", 10)
            };

            RadioButton radButton = new RadioButton
            {
                Text = "RAD",
                Location = new Point(20, 20),
                Checked = true,
                Font = new Font("Arial", 10)
            };

            RadioButton degButton = new RadioButton
            {
                Text = "DEG",
                Location = new Point(100, 20),
                Font = new Font("Arial", 10)
            };

            radButton.CheckedChanged += (s, e) => isRadians = true;
            degButton.CheckedChanged += (s, e) => isRadians = false;

            modeGroup.Controls.Add(radButton);
            modeGroup.Controls.Add(degButton);
            this.Controls.Add(modeGroup);
        }

        private void CreateButtons()
        {
            int startX = 20;
            int startY = 160; // Увеличил отступ от панели режимов
            int buttonWidth = 85; // Уменьшил ширину кнопок
            int buttonHeight = 60;
            int spacing = 5;

            string[,] buttonLayout = {
                {"1", "2", "3", "+", "√", "sin"},
                {"4", "5", "6", "-", "ln", "cos"},
                {"7", "8", "9", "*", "log", "tan"},
                {"0", ".", "(-)", "/", "del", "Abs"},
                {"π", "e", "Ans", "^", "C", "log"},
                {"(", ")", ".", "∑", "=", "="}
            };

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    string text = buttonLayout[row, col];
                    int currentButtonWidth = buttonWidth;

                    // Кнопка "=" занимает 2 колонки
                    if (text == "=" && col == 4)
                    {
                        currentButtonWidth = buttonWidth * 2 + spacing;
                        col++;
                    }

                    Button btn = new Button
                    {
                        Text = text,
                        Location = new Point(startX + col * (buttonWidth + spacing),
                                           startY + row * (buttonHeight + spacing)),
                        Size = new Size(currentButtonWidth, buttonHeight),
                        Font = new Font("Arial", 14, FontStyle.Bold),
                        Tag = text,
                        BackColor = GetButtonColor(text),
                        FlatStyle = FlatStyle.Flat
                    };

                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.DarkGray;

                    btn.Click += Button_Click;
                    this.Controls.Add(btn);

                    // Если была широкая кнопка "=", сбрасываем col
                    if (currentButtonWidth > buttonWidth)
                    {
                        col--;
                    }
                }
            }
        }

        private Color GetButtonColor(string text)
        {
            // Цифры
            if (text == "0" || text == "1" || text == "2" || text == "3" ||
                text == "4" || text == "5" || text == "6" || text == "7" ||
                text == "8" || text == "9" || text == ".")
                return Color.WhiteSmoke;

            // Смена знака
            if (text == "(-)")
                return Color.LightYellow;

            // Основные операции
            if (text == "+" || text == "-" || text == "*" || text == "/" || text == "^")
                return Color.Orange;

            // Равенство
            if (text == "=")
                return Color.OrangeRed;

            // Очистка и удаление
            if (text == "C" || text == "del")
                return Color.LightCoral;

            // Функции
            if (text == "sin" || text == "cos" || text == "tan" || text == "√" ||
                text == "ln" || text == "log" || text == "Abs" || text == "∑")
                return Color.LightBlue;

            // Константы
            if (text == "π" || text == "e" || text == "Ans")
                return Color.LightGreen;

            // Скобки
            if (text == "(" || text == ")")
                return Color.LightYellow;

            return Color.White;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string text = btn.Tag.ToString();

            try
            {
                // Цифры
                if (text == "0" || text == "1" || text == "2" || text == "3" ||
                    text == "4" || text == "5" || text == "6" || text == "7" ||
                    text == "8" || text == "9")
                {
                    if (newOperation)
                    {
                        currentInput = text;
                        newOperation = false;
                    }
                    else
                    {
                        currentInput += text;
                    }
                    display.Text = currentInput;
                }
                // Точка
                else if (text == ".")
                {
                    if (!currentInput.Contains("."))
                    {
                        if (string.IsNullOrEmpty(currentInput))
                            currentInput = "0";
                        currentInput += ".";
                        display.Text = currentInput;
                    }
                }
                // Базовые операции
                else if (text == "+" || text == "-" || text == "*" || text == "/" || text == "^")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        result = double.Parse(currentInput);
                        operation = text;
                        newOperation = true;
                    }
                }
                // Равенство
                else if (text == "=")
                {
                    Calculate();
                }
                // Очистка
                else if (text == "C")
                {
                    currentInput = "";
                    result = 0;
                    operation = "";
                    display.Text = "0";
                    newOperation = true;
                }
                // Удаление
                else if (text == "del")
                {
                    if (currentInput.Length > 0)
                    {
                        currentInput = currentInput.Substring(0, currentInput.Length - 1);
                        display.Text = string.IsNullOrEmpty(currentInput) ? "0" : currentInput;
                    }
                }
                // Смена знака
                else if (text == "(-)")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        value = -value;
                        currentInput = value.ToString();
                        display.Text = currentInput;
                    }
                }
                // Константы
                else if (text == "π")
                {
                    currentInput = Math.PI.ToString();
                    display.Text = currentInput;
                    newOperation = false;
                }
                else if (text == "e")
                {
                    currentInput = Math.E.ToString();
                    display.Text = currentInput;
                    newOperation = false;
                }
                else if (text == "Ans")
                {
                    currentInput = result.ToString();
                    display.Text = currentInput;
                    newOperation = false;
                }
                // Математические функции
                else if (text == "√")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        if (value >= 0)
                        {
                            result = Math.Sqrt(value);
                            currentInput = result.ToString();
                            display.Text = currentInput;
                        }
                        else
                        {
                            display.Text = "Error";
                        }
                    }
                }
                else if (text == "sin")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        value = isRadians ? value : value * Math.PI / 180;
                        result = Math.Sin(value);
                        currentInput = result.ToString();
                        display.Text = currentInput;
                    }
                }
                else if (text == "cos")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        value = isRadians ? value : value * Math.PI / 180;
                        result = Math.Cos(value);
                        currentInput = result.ToString();
                        display.Text = currentInput;
                    }
                }
                else if (text == "tan")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        value = isRadians ? value : value * Math.PI / 180;
                        result = Math.Tan(value);
                        currentInput = result.ToString();
                        display.Text = currentInput;
                    }
                }
                else if (text == "ln")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        if (value > 0)
                        {
                            result = Math.Log(value);
                            currentInput = result.ToString();
                            display.Text = currentInput;
                        }
                        else
                        {
                            display.Text = "Error";
                        }
                    }
                }
                else if (text == "log")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        if (value > 0)
                        {
                            result = Math.Log10(value);
                            currentInput = result.ToString();
                            display.Text = currentInput;
                        }
                        else
                        {
                            display.Text = "Error";
                        }
                    }
                }
                else if (text == "Abs")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double value = double.Parse(currentInput);
                        result = Math.Abs(value);
                        currentInput = result.ToString();
                        display.Text = currentInput;
                    }
                }
                else if (text == "∑")
                {
                    if (!string.IsNullOrEmpty(currentInput))
                    {
                        double sum = 0;
                        foreach (char c in currentInput)
                        {
                            if (char.IsDigit(c))
                                sum += int.Parse(c.ToString());
                        }
                        result = sum;
                        currentInput = result.ToString();
                        display.Text = currentInput;
                    }
                }
                // Скобки
                else if (text == "(")
                {
                    currentInput += "(";
                    display.Text = currentInput;
                }
                else if (text == ")")
                {
                    currentInput += ")";
                    display.Text = currentInput;
                }
            }
            catch (Exception)
            {
                display.Text = "Error";
                currentInput = "";
                newOperation = true;
            }
        }

        private void Calculate()
        {
            try
            {
                if (!string.IsNullOrEmpty(currentInput) && !string.IsNullOrEmpty(operation))
                {
                    double secondOperand = double.Parse(currentInput);

                    switch (operation)
                    {
                        case "+":
                            result += secondOperand;
                            break;
                        case "-":
                            result -= secondOperand;
                            break;
                        case "*":
                            result *= secondOperand;
                            break;
                        case "/":
                            if (secondOperand != 0)
                                result /= secondOperand;
                            else
                                throw new DivideByZeroException();
                            break;
                        case "^":
                            result = Math.Pow(result, secondOperand);
                            break;
                    }

                    currentInput = result.ToString();
                    display.Text = currentInput;
                    operation = "";
                    newOperation = true;
                }
            }
            catch (Exception)
            {
                display.Text = "Error";
                currentInput = "";
                operation = "";
                newOperation = true;
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}