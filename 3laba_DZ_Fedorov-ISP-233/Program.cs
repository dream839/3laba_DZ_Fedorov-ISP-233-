using System;

// enum light { Red, Yellow, Green }

// class Program
// {
//     static void Main()
//     {
//         // zadanie 1
//         light color = light.Green;
//         switch (color)
//         {
//             case light.Red:
//                 Console.WriteLine("Следующий цвет: Yellow");
//                 break;
//             case light.Yellow:
//                 Console.WriteLine("Следующий цвет: Green");
//                 break;
//             case light.Green:
//                 Console.WriteLine("Следующий цвет: Red");
//                 break;
//         }

//         // zadanie 6
//         Console.WriteLine("Введите n:");
//         string N = Console.ReadLine();
//         int n;
//         try
//         {
//             n = Convert.ToInt32(N);
//             int j = 0;
//             while (j <= n)
//             {
//                 Console.WriteLine($"Квадрат {j} = {j * j}");
//                 j++;
//             }
//         }
//         catch
//         {
//             Console.WriteLine("Некорректный ввод числа.");
//         }

//         // zadanie 7
//         Console.WriteLine("Введите предложение:");
//         string a = Console.ReadLine();
//         Console.WriteLine("Введите число повторений:");
//         string b = Console.ReadLine();
//         int c;
//         try
//         {
//             c = Convert.ToInt32(b);
//             int j = 0;
//             while (j < c)
//             {
//                 Console.WriteLine(a);
//                 j++;
//             }
//         }
//         catch
//         {
//             Console.WriteLine("Некорректный ввод числа.");
//         }

//         // zadanie 8
//         bool all = true;
//         int j2 = 0;
//         while (j2 < 10)
//         {
//             string nums = Console.ReadLine();
//             int num;
//             try
//             {
//                 num = Convert.ToInt32(nums);
//                 if (num % 2 != 0)
//                 {
//                     all = false;
//                 }
//             }
//             catch
//             {
//                 Console.WriteLine("Некорректный ввод числа");
//             }
//             j2++;
//         }
//         Console.WriteLine(all ? "YES" : "NO");
//     }
// }

//zadanie 2

Console.WriteLine("Введите статус (New, Processing, Shipped, Delivered):");
string statusStr = Console.ReadLine();
switch (statusStr)
{
    case "New":
    case "Processing":
        Console.WriteLine("Можно отменить");
        break;
    default:
        Console.WriteLine("Нельзя отменить");
        break;
}

//zadanie3

int i = 10;
while (i >= 1)
{
    Console.WriteLine(i);
    i--;
}

//zadanie4

int k = 1;
while (k <= 10)
{
    Console.WriteLine($"{k} * 5 = {k * 5}");
    k++;
}

//zadanie5

int y = 0;
while (y < 10)
{
    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
    y++;
}

//zadanie9

int patron = 0;
while (true)
{
    Console.WriteLine("Выстрел совершен");
    patron++;
    Console.WriteLine($"Боезапас: {patron}");
    Console.WriteLine("Введите 'Стоп' для остановки или нажмите enter для продолжения:");
    string input = Console.ReadLine();
    if (input.ToLower() == "стоп")
        break;
}
