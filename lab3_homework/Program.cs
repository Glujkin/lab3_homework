using System;

enum TrafficLight
{
    Red,
    Yellow,
    Green
}

enum OrderStatus
{
    New,
    Processing,
    Shipped,
    Delivered
}

class Program
{
    static void Main()
    {
        TrafficLight current = TrafficLight.Red;
        TrafficLight next = GetNextState(current);
        Console.WriteLine($"Следующее состояние после {current}: {next}");

        OrderStatus status1 = OrderStatus.New;
        OrderStatus status2 = OrderStatus.Shipped;
        Console.WriteLine($"Можно отменить заказ со статусом {status1}? {CanCancelOrder(status1)}");
        Console.WriteLine($"Можно отменить заказ со статусом {status2}? {CanCancelOrder(status2)}");

        for (int i = 10; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        int multiplier = 5;
        for (int i = 1; i <= 10; i++)
        {
            int result = multiplier * i;
            Console.WriteLine($"{multiplier} * {i} = {result}");
        }

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
        }

        Console.Write("Введите число n: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i <= n; i++)
        {
            int square = i * i;
            Console.WriteLine($"Квадрат числа {i} равен {square}");
        }

        Console.Write("Введите предложение: ");
        string sentence = Console.ReadLine();
        Console.Write("Введите количество повторений: ");
        int repeatCount = int.Parse(Console.ReadLine());
        for (int i = 0; i < repeatCount; i++)
        {
            Console.WriteLine(sentence);
        }

        bool allEven = true;
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Введите число {i + 1}: ");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 != 0)
            {
                allEven = false;
            }
        }
        Console.WriteLine(allEven ? "YES" : "NO");

        Console.WriteLine("Добро пожаловать на стрельбище!");
        Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");

        int ammoSpent = 0;

        for (; ; )
        {
            Console.Write("Нажмите Enter для выстрела: ");
            string input = Console.ReadLine();

            if (input.ToLower() == "стоп")
            {
                break;
            }

            Console.WriteLine("Выстрел совершен.");
            ammoSpent++;
        }

        Console.WriteLine("Стрельба завершена.");
        Console.WriteLine($"Израсходовано боеприпасов: {ammoSpent}");
    }

    static TrafficLight GetNextState(TrafficLight current)
    {
        switch (current)
        {
            case TrafficLight.Green: return TrafficLight.Red;
            case TrafficLight.Yellow: return TrafficLight.Green;
            case TrafficLight.Red: return TrafficLight.Yellow;
            default: throw new ArgumentException("Неизвестное состояние светофора");
        }
    }

    static bool CanCancelOrder(OrderStatus status)
    {
        return status == OrderStatus.New || status == OrderStatus.Processing;
    }
}


