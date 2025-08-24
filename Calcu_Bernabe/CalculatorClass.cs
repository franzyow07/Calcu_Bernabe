using System;

namespace Calcu_Bernabe
{

    public delegate double Formula(double a, double b);

    public class CalculatorClass
    {
        private Formula _calculateEvent;


        public event Formula CalculateEvent
        {
            add
            {
                _calculateEvent += value;
                Console.WriteLine("Added the Delegate");
            }
            remove
            {
                _calculateEvent -= value;
                Console.WriteLine("Removed the Delegate");
            }
        }


        public double GetSum(double a, double b) => a + b;
        public double GetDifference(double a, double b) => a - b;


        public double GetProduct(double a, double b) => a * b;
        public double GetQuotient(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
            return a / b;
        }
    }
}