int days = 5;
int lessonsPerDay = 6;
bool found = false;

for (int day = 1; day <= days && !found; day++)
{
    for (int lesson = 1; lesson <= lessonsPerDay; lesson++)
    {
        bool isFree = (day == 2 && lesson == 5);

        if (isFree)
        {
            Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
            found = true;
            break;
        }
    }
}

if (!found)
{
    Console.WriteLine("Свободных слотов нет");
}

int[] numbers = { -3, 5, 0, 8, -2, 11 };
int positiveSum = 0;

foreach (int num in numbers)
{
    if (num <= 0)
    {
        continue;
    }

    positiveSum += num;
}

Console.WriteLine($"Сумма положительных чисел: {positiveSum}");
