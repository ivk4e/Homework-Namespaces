using System.Data;

namespace SimpleCalculator
{
	internal class Calculator
	{
		public int Addition(int num1, int num2) => num1 + num2;

		public double Addition(double num1, double num2) => Math.Round(num1 + num2, 2);

		public int Subtract(int num1, int num2) => num1 - num2;

		public double Subtract(double num1, double num2) => Math.Round(num1 - num2, 2);

		public int Multiply(int num1, int num2) => num1 * num2;

		public double Multiply(double num1, double num2) => Math.Round(num1 * num2, 2);

		public string Divide(int num1, int num2)
		{
			if (num2 == 0)
			{
				return "Error. Cannot divide by zero!";
			}
			return (num1 / num2).ToString();
		}

		public string Divide(double num1, double num2)
		{
			if (num2 == 0)
			{
				return "Error. Cannot divide by zero!";
			}
			return Math.Round(num1 / num2, 2).ToString();
		}
	}

	internal class Program
	{
		private static void Main()
		{
			Console.WriteLine("Enter first number:");
			string num1Input = Console.ReadLine();
			Console.WriteLine("Enter second number:");
			string num2Input = Console.ReadLine();

			while (string.IsNullOrWhiteSpace(num1Input) || string.IsNullOrWhiteSpace(num2Input))
			{
				Console.WriteLine("You must enter numbers!");

				Console.WriteLine("Enter first number:");
				num1Input = Console.ReadLine();
				Console.WriteLine("Enter second number:");
				num2Input = Console.ReadLine();
			}

			bool isDouble = num1Input.Contains('.') || num1Input.Contains(',') ||
							num2Input.Contains('.') || num2Input.Contains(',');

			Console.WriteLine("Enter operation (+, -, *, /):");
			char operatorInput = char.Parse(Console.ReadLine());
			while (operatorInput != '+' && operatorInput != '-' && operatorInput != '*' && operatorInput != '/')
			{
				Console.WriteLine("Invalid operator. Try again!");
				operatorInput = char.Parse(Console.ReadLine());
			}

			if (operatorInput == '/') // for the dividing; if we have 10 / 3 => 3.33
			{
				isDouble = true;
			}

			Calculator calculator = new Calculator();

			if (isDouble)
			{
				if (!double.TryParse(num1Input, out double num1) || !double.TryParse(num2Input, out double num2))
				{
					Console.WriteLine("Some of the numbers are invalid!");
					return;
				}
				switch (operatorInput)
				{
					case '+': Console.WriteLine(calculator.Addition(num1, num2)); break;
					case '-': Console.WriteLine(calculator.Subtract(num1, num2)); break;
					case '*': Console.WriteLine(calculator.Multiply(num1, num2)); break;
					case '/': Console.WriteLine(calculator.Divide(num1, num2)); break;
				}
			}
			else
			{
				if (!int.TryParse(num1Input, out int num1) || !int.TryParse(num2Input, out int num2))
				{
					Console.WriteLine("Some of the numbers are invalid!");
					return;
				}
				switch (operatorInput)
				{
					case '+': Console.WriteLine(calculator.Addition(num1, num2)); break;
					case '-': Console.WriteLine(calculator.Subtract(num1, num2)); break;
					case '*': Console.WriteLine(calculator.Multiply(num1, num2)); break;
					case '/': Console.WriteLine(calculator.Divide(num1, num2)); break;
				}
			}
		}
	}
}