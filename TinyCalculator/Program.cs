
using System.Diagnostics.CodeAnalysis;

Console.WriteLine("== Tiny Calculator ==");
double a, b;
while (true)
{

    Console.Write("Linker Operand: ");

    if (double.TryParse(WriteWithColor(ConsoleColor.Green), out a) == false)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Das ist eine ungültige Zahl!");
        Console.ResetColor();

    }
    else
    {
        break;
    }
}
while(true) {
    Console.Write("Recher Operand: ");
    if (int.TryParse(WriteWithColor(ConsoleColor.Green), out b) == false)
    {
        Console.ForegroundColor= ConsoleColor.Red;
        Console.WriteLine("Das ist eine ungültige Zahl!");
        Console.ResetColor();
        
    }
    else
    {
        break;
    }
}
while (true)
{
    Console.Write("Recher Operand: ");
    if (double.TryParse(WriteWithColor(ConsoleColor.Green), out b) == false)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Das ist eine ungültige Zahl!");
        Console.ResetColor();
        ;
    }
    else
    {
        break;
    }
}
    Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}");
string WriteWithColor(ConsoleColor color)
{
    Console.ForegroundColor = color;
    string input = Console.ReadLine();
    Console.ResetColor();
    return input;
}
