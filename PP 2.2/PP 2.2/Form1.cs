using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PP_2._2
{
    public partial class Form1 : Form
    {
        TextBox sizeTextBox;
        Label resultLabel;
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void CreateControls()
        {
            Label sizeLabel = new Label();
            sizeLabel.Text = "Введите размер массива N:";
            sizeLabel.Location = new System.Drawing.Point(20, 20);
            sizeLabel.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(sizeLabel);

            sizeTextBox = new TextBox();
            sizeTextBox.Location = new System.Drawing.Point(180, 20);
            sizeTextBox.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(sizeTextBox);

            Button analyzeButton = new Button();
            analyzeButton.Text = "Создать и найти min/max";
            analyzeButton.Location = new System.Drawing.Point(20, 60);
            analyzeButton.Size = new System.Drawing.Size(200, 30);
            analyzeButton.Click += AnalyzeButton_Click;
            this.Controls.Add(analyzeButton);

            resultLabel = new Label();
            resultLabel.Location = new System.Drawing.Point(20, 110);
            resultLabel.Size = new System.Drawing.Size(400, 100);
            resultLabel.Font = new System.Drawing.Font("Consolas", 10);
            this.Controls.Add(resultLabel);
        }

        private void AnalyzeButton_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(sizeTextBox.Text);

                if (n <= 0)
                {
                    resultLabel.Text = "Размер массива должен быть положительным!";
                    return;
                }

                int[] array = new int[n];

                string arrayContent = "Массив: ";
                for (int i = 0; i < n; i++)
                {
                    array[i] = random.Next(1, 101); 
                    arrayContent += array[i] + " ";
                }

                int min = array[0];
                int max = array[0];
                int minIndex = 0;
                int maxIndex = 0;

                for (int i = 1; i < n; i++)
                {
                    if (array[i] < min)
                    {
                        min = array[i];
                        minIndex = i;
                    }
                    if (array[i] > max)
                    {
                        max = array[i];
                        maxIndex = i;
                    }
                }

                resultLabel.Text = arrayContent + "\n\n" +
                                  $"Минимальный элемент: {min} (индекс {minIndex})\n" +
                                  $"Максимальный элемент: {max} (индекс {maxIndex})";
            }
            catch (FormatException)
            {
                resultLabel.Text = "Ошибка! Введите целое число.";
            }
        }
    }
}