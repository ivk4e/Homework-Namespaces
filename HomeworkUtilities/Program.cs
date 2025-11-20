namespace HomeworkUtilities
{
	public static class Printer
	{
		public static void PrintMessage(string message)
		{
			Console.WriteLine(message);
		}
	}

	public static class Calculation
	{
		public static void CalculateIntegers(int num1, int num2)
		{
			var result = num1 + num2;
			Console.WriteLine(result);
		}
	}

	public class Program
	{
		private static void Main()
		{
			string message = Console.ReadLine();
			Printer.PrintMessage(message);

			const int num1 = 10;
			int num2 = int.Parse(Console.ReadLine());

			Calculation.CalculateIntegers(num1 + 1, num2); // if num2 = 2 the result will be 13
														   // because we are not reassigning num1
		}
	}
}