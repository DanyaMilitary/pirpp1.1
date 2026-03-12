using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PP_2._1
{
    public partial class Form1 : Form
    {
        int[] numbers = new int[10];
        TextBox[] textBoxes = new TextBox[10];
        Label resultLabel;

        public Form1()
        {
            InitializeComponent();
            CreateInputFields();
        }

        private void CreateInputFields()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Введите 10 целых чисел:";
            titleLabel.Location = new System.Drawing.Point(20, 20);
            titleLabel.Size = new System.Drawing.Size(300, 20);
            this.Controls.Add(titleLabel);

            for (int i = 0; i < 10; i++)
            {
                Label label = new Label();
                label.Text = $"Число {i + 1}:";
                label.Location = new System.Drawing.Point(20, 50 + i * 30);
                label.Size = new System.Drawing.Size(60, 20);
                this.Controls.Add(label);

                textBoxes[i] = new TextBox();
                textBoxes[i].Location = new System.Drawing.Point(90, 50 + i * 30);
                textBoxes[i].Size = new System.Drawing.Size(100, 20);
                this.Controls.Add(textBoxes[i]);
            }

            Button calcButton = new Button();
            calcButton.Text = "Вычислить сумму";
            calcButton.Location = new System.Drawing.Point(20, 350);
            calcButton.Size = new System.Drawing.Size(150, 30);
            calcButton.Click += CalcButton_Click;
            this.Controls.Add(calcButton);

            resultLabel = new Label();
            resultLabel.Location = new System.Drawing.Point(20, 390);
            resultLabel.Size = new System.Drawing.Size(350, 30);
            resultLabel.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.Controls.Add(resultLabel);
        }

        private void CalcButton_Click(object sender, EventArgs e)
        {
            try
            {
                int sum = 0;

                for (int i = 0; i < 10; i++)
                {
                    numbers[i] = int.Parse(textBoxes[i].Text);
                    sum += numbers[i];
                }

                resultLabel.Text = $"Сумма всех элементов: {sum}";
            }
            catch (FormatException)
            {
                resultLabel.Text = "Ошибка! Введите целые числа во все поля."; 
            }
        }
    }
}