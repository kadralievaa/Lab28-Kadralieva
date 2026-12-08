
int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}

int target = ReadIntInRange("Какое число найти: ", -100, 100);

// 1
int linearIndexOriginal = LinearSearch(numbers, target);

// 2
int[] bubbleSorted = CopyArray(numbers);
int[] selectionSorted = CopyArray(numbers);

// 3
BubbleSort(bubbleSorted);
SelectionSort(selectionSorted);

// 4-5
int linearIndexSorted = LinearSearch(bubbleSorted, target);
int binaryIndex = BinarySearchFirst(bubbleSorted, target);

// 6-7
Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine();
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
Console.WriteLine();

PrintSearchResult("Линейный поиск в исходном массиве", linearIndexOriginal);
PrintSearchResult("Линейный поиск в отсортированном массиве", linearIndexSorted);
PrintSearchResult("Двоичный поиск в отсортированном массиве", binaryIndex);


int[] CopyArray(int[] numbers)
{
    int[] copy = new int[numbers.Length];

    for (int i = 0; i < numbers.Length; i++)
    {
        copy[i] = numbers[i];
    }
    return copy;
}

int LinearSearch(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}

int BinarySearchFirst(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;
    while (left <= right)
    {
        int middle = left + (right - left) / 2;
        if (numbers[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (numbers[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }
    return result;
}

void BubbleSort(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;
        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] > numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }
        if (!swapped)
        {
            break;
        }
    }
}

void SelectionSort(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        int minIndex = i;

        for (int j = i + 1; j < numbers.Length; j++)
        {
            if (numbers[j] < numbers[minIndex])
            {
                minIndex = j;
            }
        }

        if (minIndex != i)
        {
            int temp = numbers[i];
            numbers[i] = numbers[minIndex];
            numbers[minIndex] = temp;
        }
    }
}

int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}
void PrintSearchResult(string title, int index)
{
    if (index == -1)
    {
        Console.WriteLine($"{title}: значение не найдено");
    }
    else
    {
        Console.WriteLine($"{title}: первый индекс {index}");
    }
}

// Самостоятельное задание 1

void BubbleSortDescending(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        bool swap= false;

        for (int j = 0; j < numbers.Length - 1 - i; j++)
        {
            if (numbers[j] < numbers[j + 1])
            {
                int temp = numbers[j];
                numbers[j] = numbers[j + 1];
                numbers[j + 1] = temp;
                swap = true;
            }
        }
        if (!swap)
        {
            break;
        }
    }
}


int[] descendingSorted = CopyArray(numbers);
BubbleSortDescending(descendingSorted);

Console.WriteLine();
Console.WriteLine($"Сортировка по убыванию: [{string.Join(" ", descendingSorted)}]");