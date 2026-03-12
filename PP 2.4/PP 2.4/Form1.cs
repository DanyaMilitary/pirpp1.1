using System;
using System.Drawing;
using System.Windows.Forms;

namespace PP_2._4
{
    public partial class Form1 : Form
    {
        TextBox[] inputTextBoxes = new TextBox[5];
        Label originalArrayLabel;
        Label reversedArrayLabel;
        RadioButton rbNewArray;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void CreateControls()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Введите 5 целых чисел:";
            titleLabel.Location = new Point(20, 20);
            titleLabel.Size = new Size(200, 25);
            titleLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(titleLabel);

            for (int i = 0; i < 5; i++)
            {
                Label label = new Label();
                label.Text = $"Число {i + 1}:";
                label.Location = new Point(20, 60 + i * 35);
                label.Size = new Size(60, 25);
                this.Controls.Add(label);

                inputTextBoxes[i] = new TextBox();
                inputTextBoxes[i].Location = new Point(90, 60 + i * 35);
                inputTextBoxes[i].Size = new Size(100, 25);
                this.Controls.Add(inputTextBoxes[i]);
            }

            Button reverseButton = new Button();
            reverseButton.Text = "Выполнить реверс";
            reverseButton.Location = new Point(20, 250);
            reverseButton.Size = new Size(150, 35);
            reverseButton.BackColor = Color.LightBlue;
            reverseButton.Click += ReverseButton_Click;
            this.Controls.Add(reverseButton);

            Label originalLabel = new Label();
            originalLabel.Text = "Исходный массив:";
            originalLabel.Location = new Point(20, 300);
            originalLabel.Size = new Size(120, 20);
            originalLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.Controls.Add(originalLabel);

            originalArrayLabel = new Label();
            originalArrayLabel.Location = new Point(150, 300);
            originalArrayLabel.Size = new Size(300, 25);
            originalArrayLabel.Font = new Font("Consolas", 10);
            originalArrayLabel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(originalArrayLabel);

            Label reversedLabel = new Label();
            reversedLabel.Text = "Результат:";
            reversedLabel.Location = new Point(20, 340);
            reversedLabel.Size = new Size(120, 20);
            reversedLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            this.Controls.Add(reversedLabel);

            reversedArrayLabel = new Label();
            reversedArrayLabel.Location = new Point(150, 340);
            reversedArrayLabel.Size = new Size(300, 50);
            reversedArrayLabel.Font = new Font("Consolas", 10);
            reversedArrayLabel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(reversedArrayLabel);
        }

        private void ReverseButton_Click(object sender, EventArgs e)
        {
            try
            {
                int[] originalArray = new int[5];
                for (int i = 0; i < 5; i++)
                {
                    originalArray[i] = int.Parse(inputTextBoxes[i].Text);
                }

                originalArrayLabel.Text = string.Join(" ", originalArray);

                if (rbNewArray.Checked)
                {
                    int[] reversedArray = new int[5];
                    for (int i = 0; i < 5; i++)
                    {
                        reversedArray[i] = originalArray[4 - i];
                    }
                    reversedArrayLabel.Text = "Новый массив: " + string.Join(" ", reversedArray);
                }
                else
                {
                    for (int i = 0; i < 5 / 2; i++)
                    {
                        int temp = originalArray[i];
                        originalArray[i] = originalArray[4 - i];
                        originalArray[4 - i] = temp;
                    }
                    reversedArrayLabel.Text = "Измененный массив: " + string.Join(" ", originalArray);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка! Введите целые числа во все поля.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}