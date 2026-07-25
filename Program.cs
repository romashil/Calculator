using System;

public class MainClass
{
    public static void Main()
    {
        Console.Write("Введите первое число: ");
        double numb = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите оператор (+, -, *, /): ");
        string word = Console.ReadLine();
        Console.Write("Введите второе число: ");
        double numb1 = Convert.ToDouble(Console.ReadLine());

        if (word=="+")
        {
            Console.WriteLine(numb+numb1);
        }
        else if (word=="-")
        {
            Console.WriteLine(numb-numb1);
        }
        else if (word=="*")
        {
            Console.WriteLine(numb*numb1);
        }
        else if (word=="/")
        {
            if (numb1 == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль");
            }
            else
            {
                Console.WriteLine(numb / numb1);
            }
	    }
        else
        {
            Console.WriteLine("Неизвестный оператор");
        }
    }
}
