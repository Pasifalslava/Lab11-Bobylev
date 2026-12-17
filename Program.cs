int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
int sumPoints = 0;
int submittedCount = 0;

foreach (int points in pointsPerLab)
{
    if (points < 0)
    {
        continue;
    }

    sumPoints += points;
    submittedCount++;
}

Console.WriteLine($"Сумма баллов: {sumPoints}");
Console.WriteLine($"Сдано работ: {submittedCount}");

int[] numbers = { 4, 6, 7, 9, 10, 12, 13 };
int sumNotDivBy3 = 0;

foreach (int num in numbers)
{
    if (num % 3 == 0)
    {
        continue;
    }

    sumNotDivBy3 += num;
}

Console.WriteLine($"Сумма чисел, не кратных 3: {sumNotDivBy3}");
