
using Lab9.Core;

Calculator calculator = new Calculator();

Console.WriteLine("Лабораторная работа №9");
Console.WriteLine("Простой калькулятор");
Console.WriteLine();

Console.WriteLine($"Сложение: 10 + 5 = {calculator.Add(10, 5)}");
Console.WriteLine($"Вычитание: 10 - 5 = {calculator.Subtract(10, 5)}");
Console.WriteLine($"Умножение: 10 * 5 = {calculator.Multiply(10, 5)}");
Console.WriteLine($"Деление: 10 / 5 = {calculator.Divide(10, 5)}");
