Console.WriteLine("== Tiny calculator ==");

Console.ForegroundColor = ConsoleColor.Magenta;

const string title = "Operand 1";
int a = ReadOperand(title);

const string title2 = "Operand 2";
int b = ReadOperand(title2);
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"{a} + {b} = {a + b}");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"{a} - {b} = {a - b}");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine($"{a} * {b} = {a * b}");
Console.ForegroundColor = ConsoleColor.Blue;
if (b == 0)
{
    Console.WriteLine($"{a} / {b} = undefined/endless");
}
else
{
    Console.WriteLine($"{a} / {b} = {a / b}");
}
Console.ResetColor();

static int ReadOperand(string title)
{
    Console.Write($"{title}: ");
    int operand;
    while (!int.TryParse(Console.ReadLine(), out operand))
    {
        Console.WriteLine($"FEHLER: {title} ist keine Zahl");
        Console.Write($"{title}: ");
    }

    return operand;
}