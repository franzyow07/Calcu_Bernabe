using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Calcu_Bernabe
{
    public partial class Form1 : Form
    {
        private readonly CalculatorClass cal = new CalculatorClass();

        public Form1()
        {
            InitializeComponent();


            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new object[] { "+", "-", "*", "/" });
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;

            button1.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2;
            try
            {

                num1 = Convert.ToDouble(textBox1.Text);
                num2 = Convert.ToDouble(textBox2.Text);
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values.", "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var op = comboBox1.SelectedItem as string;
            if (string.IsNullOrEmpty(op))
            {
                MessageBox.Show("Please select an operator.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double result;
            try
            {
                switch (op)
                {
                    case "+":
                        cal.CalculateEvent += cal.GetSum;
                        result = cal.GetSum(num1, num2);
                        cal.CalculateEvent -= cal.GetSum;
                        break;
                    case "-":
                        cal.CalculateEvent += cal.GetDifference;
                        result = cal.GetDifference(num1, num2);
                        cal.CalculateEvent -= cal.GetDifference;
                        break;
                    case "*":
                        cal.CalculateEvent += cal.GetProduct;
                        result = cal.GetProduct(num1, num2);
                        cal.CalculateEvent -= cal.GetProduct;
                        break;
                    case "/":
                        cal.CalculateEvent += cal.GetQuotient;
                        result = cal.GetQuotient(num1, num2);
                        cal.CalculateEvent -= cal.GetQuotient;
                        break;
                    default:
                        MessageBox.Show("Unknown operator.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            label4.Text = $"{result}";
        }
    }
}