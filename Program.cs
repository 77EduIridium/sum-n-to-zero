using System;

class Program
{
    /// <summary>
    /// Программа, которая запрашивает у пользователя числа до тех пор,
    /// пока он не введет 0, и выводит сумму всех введенных чисел
    /// </summary>
    static void Main()
    {
        int sum = 0; // сумма введенных чисел

        while (true) // бесконечный цикл, будет прерван при вводе 0
        {
            Console.Write("Enter a number (0 to stop): ");
            string input = Console.ReadLine(); // основной ввод пользователя

            if (int.TryParse(input, out int number)) // безопасное преобразование строки в число
            {
                if (number == 0) break; // если введено 0, прерываем цикл
                sum += number; // складываем введенное число к сумме
            }
            else
            {
                Console.WriteLine("Invalid input, please enter a number."); // не числовой ввод
            }
        }

        Console.WriteLine($"Total sum: {sum}"); // выводим общую сумму введенных чисел
    }
}