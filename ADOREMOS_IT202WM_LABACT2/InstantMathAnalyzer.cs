using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ADOREMOS_IT202WM_LABACT2
{
    public partial class InstantMathAnalyzer : Form
    {
        public InstantMathAnalyzer()
        {
            InitializeComponent();
        }

        private void InstantMathAnalyzer_Load(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);

            // Calculate absolute values for each number
            double absNum1 = Math.Abs(num1);
            double absNum2 = Math.Abs(num2);
            double absNum3 = Math.Abs(num3);
            double absNum4 = Math.Abs(num4);
            double absNum5 = Math.Abs(num5);

            // Fix: Correctly concatenate absolute values into a string
            string absoluteValues = absNum1 + ", " + absNum2 + ", " + absNum3 + ", " + absNum4 + ", " + absNum5;

            // Calculate square roots for each number
            double squareRoot1 = Math.Round(Math.Sqrt(num1), 2);
            double squareRoot2 = Math.Round(Math.Sqrt(num2), 2);
            double squareRoot3 = Math.Round(Math.Sqrt(num3), 2);
            double squareRoot4 = Math.Round(Math.Sqrt(num4), 2);
            double squareRoot5 = Math.Round(Math.Sqrt(num5), 2);

            string squareRoots = squareRoot1 + ", " + squareRoot2 + ", " + squareRoot3 + ", " + squareRoot4 + ", " + squareRoot5;

            double floorValue1 = Math.Floor(num1);
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);

            string floorValues = floorValue1 + ", " + floorValue2 + ", " + floorValue3 + ", " + floorValue4 + ", " + floorValue5;

            labelResult.Text =
                "Minimum: " + min +
                "\nMaximum: " + max +
                "\nAbsolute Values: " + absoluteValues +
                "\nSquare Roots: " + squareRoots +
                "\nFloor Value: " + floorValues;

        }


        private void clearButton_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void clearButton_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
