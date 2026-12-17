int[] numbers = { 12, -5, 18, 35, 52, 21, -4, 49, 0 };
int countInRange = 0;

foreach (int number in numbers)
{
    if (number < 10 || number > 40)
    {
        continue;
    }

    countInRange++;
}

Console.WriteLine($"Количество чисел в диапазоне от 10 до 40: {countInRange}");
