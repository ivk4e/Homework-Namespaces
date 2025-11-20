using System.Data;

namespace SimpleCalculator
{
	internal static class Calculator
	{
		public static int Addition(int num1, int num2) => num1 + num2;

		public static double Addition(double num1, double num2) => Math.Round(num1 + num2, 2);

		public static int Subtract(int num1, int num2) => num1 - num2;

		public static double Subtract(double num1, double num2) => Math.Round(num1 - num2, 2);

		public static int Multiply(int num1, int num2) => num1 * num2;

		public static double Multiply(double num1, double num2) => Math.Round(num1 * num2, 2);

		public static string Divide(double num1, double num2)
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

			int num1, num2;

			while (string.IsNullOrWhiteSpace(num1Input)
				|| string.IsNullOrWhiteSpace(num2Input)
				|| !int.TryParse(num1Input, out num1)
				|| !int.TryParse(num2Input, out num2))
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

			if (isDouble)
			{
				switch (operatorInput)
				{
					case '+': Console.WriteLine(Calculator.Addition(num1, num2)); break;
					case '-': Console.WriteLine(Calculator.Subtract(num1, num2)); break;
					case '*': Console.WriteLine(Calculator.Multiply(num1, num2)); break;
					case '/': Console.WriteLine(Calculator.Divide(num1, num2)); break;
				}
			}
			else
			{
				switch (operatorInput)
				{
					case '+': Console.WriteLine(Calculator.Addition(num1, num2)); break;
					case '-': Console.WriteLine(Calculator.Subtract(num1, num2)); break;
					case '*': Console.WriteLine(Calculator.Multiply(num1, num2)); break;
				}
			}
		}
	}
}