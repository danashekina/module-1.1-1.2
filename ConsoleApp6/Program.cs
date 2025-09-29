using System;

class GuessNumber
{
    static void Main()
    {
        // Генерация случайного числа от 1 до 10
        Random random = new Random();
        int secretNumber = random.Next(1, 11);

        Console.Write("Угадайте число от 1 до 10: ");

        if (int.TryParse(Console.ReadLine(), out int guess))
        {
            if (guess < 1 || guess > 10)
            {
                Console.WriteLine("Ошибка: Пожалуйста, введите число от 1 до 10.");
            }
            else if (guess == secretNumber)
            {
                Console.WriteLine($"Поздравляем! Вы угадали число: {secretNumber}.");
            }
            else
            {
                Console.WriteLine($"К сожалению, вы не угадали. Загаданное число было: {secretNumber}.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: Пожалуйста, введите корректное целое число.");
        }
    }
}