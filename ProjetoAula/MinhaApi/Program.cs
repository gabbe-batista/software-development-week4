int[] numbers = new int [10];
int s;

Random rdn = new Random();

for(int i = 0; i < numbers.Length; i++)
{
    numbers[i] = rdn.Next(0, 500);
}


for (int i = 0; i < numbers.Length; i++)
{
    Console.Write($"{numbers[i]} ");
}

for (int i = 0; i < numbers.Length - 1; i++)
{
    for (int j = i + 1; j < numbers.Length; j++)
    {
        if (numbers[i] > numbers[j])
        {
            s = numbers[i];
            numbers[i] = numbers[j];
            numbers[j] = s;
        }
    }
}

Console.WriteLine();

for (int i = 0; i < numbers.Length; i++)
{
    Console.Write($"{numbers[i]} ");
}