using Lab7.LinkedList;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Лабораторна робота 7. Варіант 10");
Console.WriteLine("Тип елементів: long");
Console.WriteLine("Структура: власний двоспрямований список");
Console.WriteLine("Додавання: включення в кінець списку");
Console.WriteLine();

long[] sourceValues = ReadValues();
DoublyLinkedLongList numbers = CreateList(sourceValues);

Console.WriteLine();
Console.WriteLine($"Початковий список: {numbers}");
Console.WriteLine($"Кількість елементів: {numbers.Count}");

int indexToRead = ReadIndex("Введіть індекс елемента для читання", numbers.Count, 2);
Console.WriteLine($"Елемент з індексом {indexToRead}: {numbers[indexToRead]}");

Console.Write("Перегляд через foreach: ");
foreach (long value in numbers)
{
    Console.Write($"{value} ");
}

Console.WriteLine();
Console.WriteLine();

long divisor = ReadNonZeroLong("Введіть число, кратність якого треба знайти", 5);
long? firstMultiple = numbers.FindFirstMultipleOf(divisor);
Console.WriteLine($"1. Перше входження елемента, кратного {divisor}: {FormatNullable(firstMultiple)}");

Console.WriteLine($"2. Сума елементів на парних позиціях: {numbers.SumAtEvenPositions()}");

long border = ReadLong("Введіть межу для створення нового списку", 15);
DoublyLinkedLongList greaterThanBorder = numbers.GetValuesGreaterThan(border);
Console.WriteLine($"3. Новий список зі значень, більших за {border}: {greaterThanBorder}");

DoublyLinkedLongList removeByIndexDemo = CreateList(sourceValues);
int indexToRemove = ReadIndex("Введіть індекс елемента для видалення", removeByIndexDemo.Count, 3);
removeByIndexDemo.RemoveAt(indexToRemove);
Console.WriteLine($"Додаткова операція: після видалення елемента з індексом {indexToRemove}: {removeByIndexDemo}");

DoublyLinkedLongList removeAverageDemo = CreateList(sourceValues);
int removedCount = removeAverageDemo.RemoveGreaterThanAverage();
Console.WriteLine($"4. Видалено елементів, більших за середнє значення: {removedCount}");
Console.WriteLine($"Список після 4-ї операції: {removeAverageDemo}");

DoublyLinkedLongList secondList = new();
secondList.AddLast(100);
secondList.AddLast(200);
secondList.AddLast(300);
Console.WriteLine();
Console.WriteLine($"Другий об'єкт списку для демонстрації: {secondList}");

static long[] ReadValues()
{
    Console.WriteLine("Введіть елементи списку через пробіл або натисніть Enter для прикладу:");
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        return new long[] { 12, 7, 25, 4, 30, 18, 5, 41, 10 };
    }

    long[] values = input
        .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(long.Parse)
        .ToArray();

    if (values.Length == 0)
    {
        throw new InvalidOperationException("Список не може бути порожнім.");
    }

    return values;
}

static DoublyLinkedLongList CreateList(IEnumerable<long> values)
{
    DoublyLinkedLongList list = new();

    foreach (long value in values)
    {
        list.AddLast(value);
    }

    return list;
}

static long ReadLong(string message, long defaultValue)
{
    Console.Write($"{message} [{defaultValue}]: ");
    string? input = Console.ReadLine();
    return string.IsNullOrWhiteSpace(input) ? defaultValue : long.Parse(input);
}

static long ReadNonZeroLong(string message, long defaultValue)
{
    while (true)
    {
        long value = ReadLong(message, defaultValue);
        if (value != 0)
        {
            return value;
        }

        Console.WriteLine("Значення не може бути 0, бо на 0 ділити не можна.");
    }
}

static int ReadIndex(string message, int count, int defaultValue)
{
    int safeDefault = Math.Clamp(defaultValue, 0, count - 1);

    while (true)
    {
        Console.Write($"{message} від 0 до {count - 1} [{safeDefault}]: ");
        string? input = Console.ReadLine();
        int value = string.IsNullOrWhiteSpace(input) ? safeDefault : int.Parse(input);

        if (value >= 0 && value < count)
        {
            return value;
        }

        Console.WriteLine("Індекс виходить за межі списку.");
    }
}

static string FormatNullable(long? value)
{
    return value.HasValue ? value.Value.ToString() : "не знайдено";
}
