using System;

public class MainClass
{
    public static void Main()
    {
        double numb = 0;
        string word = "";
        double numb1 = 0;
        while (true)
        {
            Console.Write("Введите первое число: ");
            try
            {
                numb = Convert.ToDouble(Console.ReadLine());
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Вы ввели не число.");
            }
        }
        while (true)
        {
            Console.Write("Введите оператор (+, -, *, /): ");
            word = Console.ReadLine();
            if (word == "+" || word == "-" || word == "*" || word == "/")
            {
                break;
            }
            else
            {
                Console.WriteLine("Ошибка! Неизвестный оператор.");
            }
        }
        while (true)
        {
            Console.Write("Введите второе число: ");
            try
            {
                numb1 = Convert.ToDouble(Console.ReadLine());
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Вы ввели не число.");
            }
        }
        switch (word)
        {
            case "+":
                Console.WriteLine(numb + numb1);
                break;
            case "-":
                Console.WriteLine(numb - numb1);
                break;
            case "*":
                Console.WriteLine(numb * numb1);
                break;
            case "/":
                try
                {
                    Console.WriteLine(numb / numb1);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Ошибка! Вы делите на ноль.");
                }
                break;
            default:
                Console.WriteLine("Неизвестная ошибка!");
                break;
        }
        Console.ReadKey();
    }
}
