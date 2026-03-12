using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PP_2._3
{
    public partial class Form1 : Form
    {
        Label resultLabel;
        Label arrayLabel;
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void CreateControls()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Массив из 15 случайных чисел (от 10 до 50)";
            titleLabel.Location = new Point(20, 20);
            titleLabel.Size = new Size(350, 25);
            titleLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(titleLabel);

            Button countButton = new Button();
            countButton.Text = "Сгенерировать и подсчитать";
            countButton.Location = new Point(20, 60);
            countButton.Size = new Size(200, 35);
            countButton.BackColor = Color.LightBlue;
            countButton.Font = new Font("Arial", 9, FontStyle.Bold);
            countButton.Click += CountButton_Click;
            this.Controls.Add(countButton);

            arrayLabel = new Label();
            arrayLabel.Location = new Point(20, 110);
            arrayLabel.Size = new Size(400, 60);
            arrayLabel.Font = new Font("Consolas", 10);
            arrayLabel.BorderStyle = BorderStyle.FixedSingle;
            arrayLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(arrayLabel);

            resultLabel = new Label();
            resultLabel.Location = new Point(20, 180);
            resultLabel.Size = new Size(400, 60);
            resultLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(resultLabel);
        }

        private void CountButton_Click(object sender, EventArgs e)
        {
            int[] numbers = new int[15];

            string arrayContent = "";
            for (int i = 0; i < 15; i++)
            {
                numbers[i] = random.Next(10, 51); 
                arrayContent += numbers[i];

                if (i < 14)
                    arrayContent += ", ";

                if ((i + 1) % 5 == 0 && i < 14)
                    arrayContent += "\n";
            }

            arrayLabel.Text = arrayContent;

            int evenCount = 0;
            int oddCount = 0;

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            resultLabel.Text = $"Четных чисел: {evenCount}\n" + $"Нечетных чисел: {oddCount}";
        }
    }
}