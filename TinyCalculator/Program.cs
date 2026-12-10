Console.WriteLine("== Tiny Calculator ==");
double a, b;
string op;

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
while (true)
{
    Console.Write("Operator (+, -, *, /): ");
    op = WriteWithColor(ConsoleColor.Green);

    if (op == "+" || op == "-" || op == "*" || op == "/")
    {
        break;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ungültiger Operator! Bitte +, -, * oder / eingeben.");
        Console.ResetColor();
    }
}


while (true)
{
    Console.Write("Rechter Operand: ");
    if (double.TryParse(WriteWithColor(ConsoleColor.Green), out b) == false)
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

switch (op)
{
    case "+":
        Console.WriteLine($"{a} + {b} = {a + b}");
        break;
    case "-":
        Console.WriteLine($"{a} - {b} = {a - b}");
        break;
    case "*":
        Console.WriteLine($"{a} * {b} = {a * b}");
        break;
    case "/":
        if (b == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Division durch 0 ist nicht erlaubt!");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine($"{a} / {b} = {a / b}");
        }
        break;
}

string WriteWithColor(ConsoleColor color)
{
    Console.ForegroundColor = color;
    string input = Console.ReadLine() ?? "";
    Console.ResetColor();
    return input;
}