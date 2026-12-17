int[] temperatures = { 12, -5, 18, 0, 52, 21, -4, 49 };

int index = -1;

for (int i = 0; i < temperatures.Length; i++)
{
    if (temperatures[i] < 0)
    {
        index = i;
        break;
    }
}

if (index >= 0)
{
    Console.WriteLine($"Индекс: {index}");
}
else
{
    Console.WriteLine("Отрицательных чисел нет");
}
