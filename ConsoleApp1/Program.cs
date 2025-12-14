

Console.WriteLine("Практическая работа по Git");
Console.WriteLine("==========================");

Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();

Console.Write("Введите ваш возраст: ");
int age = int.Parse(Console.ReadLine());

Console.WriteLine($"\nПривет, {name}!");
Console.WriteLine($"Тебе {age} лет.");

if (age >= 18)
{
    Console.WriteLine("Ты совершеннолетний(яя). Соболезную!");
}
else
{
    Console.WriteLine("Ты несовершеннолетний(яя). Поздравляю!");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
