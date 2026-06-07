using System;
using System.Threading;

class Program
{
    static int[] array;
    static int globalMin;
    static int globalMinIndex;
    static object locker = new object();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть розмір масиву: ");
        int size = int.Parse(Console.ReadLine()!);

        Console.Write("Введіть кількість потоків: ");
        int threadCount = int.Parse(Console.ReadLine()!);

        array = new int[size];

        Random random = new Random();

        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(1, 100000);
        }

        int negativeIndex = random.Next(0, size);
        array[negativeIndex] = -random.Next(1, 1000);

        globalMin = array[0];
        globalMinIndex = 0;

        Thread[] threads = new Thread[threadCount];

        int partSize = size / threadCount;

        for (int i = 0; i < threadCount; i++)
        {
            int start = i * partSize;
            int end = (i == threadCount - 1) ? size : start + partSize;
            int threadId = i + 1;

            threads[i] = new Thread(() =>
            {
                FindMin(start, end, threadId);
            });

            threads[i].Start();
        }

        for (int i = 0; i < threadCount; i++)
        {
            threads[i].Join();
        }

        Console.WriteLine();
        Console.WriteLine($"Мінімальний елемент масиву: {globalMin}");
        Console.WriteLine($"Індекс мінімального елемента: {globalMinIndex}");
    }

    static void FindMin(int start, int end, int threadId)
    {
        int localMin = array[start];
        int localMinIndex = start;

        for (int i = start + 1; i < end; i++)
        {
            if (array[i] < localMin)
            {
                localMin = array[i];
                localMinIndex = i;
            }
        }

        lock (locker)
        {
            if (localMin < globalMin)
            {
                globalMin = localMin;
                globalMinIndex = localMinIndex;
            }
        }

        Console.WriteLine($"Потік №{threadId}: діапазон [{start}; {end - 1}], локальний мінімум = {localMin}, індекс = {localMinIndex}");
    }
}