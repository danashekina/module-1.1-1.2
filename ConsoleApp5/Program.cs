using System;

class CityFinder
{
    static void Main()
    {
        // Массив из 5 городов
        string[] cities = { "Москва", "Лондон", "Токио", "Нью-Йорк", "Париж" };

        Console.WriteLine("Список городов:");
        for (int i = 0; i < cities.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {cities[i]}");
        }

        Console.Write("\nВведите название города: ");
        string inputCity = Console.ReadLine();

        if (string.IsNullOrEmpty(inputCity))
        {
            Console.WriteLine("Ошибка: Введена пустая строка.");
            return;
        }

        // Поиск города в массиве (без учета регистра)
        int index = Array.FindIndex(cities, city => city.Equals(inputCity, StringComparison.OrdinalIgnoreCase));

        if (index != -1)
        {
            Console.WriteLine($"Город \"{inputCity}\" найден в массиве под индексом {index}.");
        }
        else
        {
            Console.WriteLine($"Город \"{inputCity}\" не найден в массиве.");
        }
    }
}
