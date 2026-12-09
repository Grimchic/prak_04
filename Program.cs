using System.Diagnostics;
using System.Runtime.InteropServices;

Console.WriteLine($"Логических процессоров: {Environment.ProcessorCount}");
Console.WriteLine($"Архитектура процесса: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"64-битный процесс: {Environment.Is64BitProcess}");

Console.WriteLine("Запуск вычислений...");
Stopwatch timer = Stopwatch.StartNew();
long result = 0;
while (timer.Elapsed.TotalSeconds < 5)
{
    for (int i = 0; i < 1_000_000; i++)
    {
        result += (long)i * i;
    }
}
Console.WriteLine($"Результат: {result}");
Console.WriteLine("Готово.");

int threadCount = Environment.ProcessorCount;
Console.WriteLine($"Логических процессоров: {threadCount}");
Console.WriteLine($"Потоков запущено: {threadCount}");
Console.WriteLine("Запуск вычислений...");
Thread[] threads = new Thread[threadCount];
for (int i = 0; i < threadCount; i++)
{
    threads[i] = new Thread(() =>
    {
        long localResult = 0;
        Stopwatch t = Stopwatch.StartNew();
        while (t.Elapsed.TotalSeconds < 5)
        {
            for (int j = 0; j < 1_000_000; j++)
            {
                localResult += (long)j * j;
            }
        }
    });
    threads[i].Start();
}
foreach (Thread thread in threads)
{
    thread.Join();
}
Console.WriteLine("Все потоки завершили работу.");

foreach (int count in new[] { 1, 2, 4, 8, 16 })
{
    Console.WriteLine($"Потоков: {count}");
    Thread[] pool = new Thread[count];
    for (int i = 0; i < count; i++)
    {
        pool[i] = new Thread(() =>
        {
            long r = 0;
            Stopwatch t = Stopwatch.StartNew();
            while (t.Elapsed.TotalSeconds < 2)
            {
                for (int j = 0; j < 1_000_000; j++)
                {
                    r += (long)j * j;
                }
            }
        });
        pool[i].Start();
    }
    foreach (Thread th in pool)
    {
        th.Join();
    }
}
