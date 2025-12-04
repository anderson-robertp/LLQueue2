namespace LLQueue2;

using System;
using System.Diagnostics;

public static class PerformanceAnalytics
{
    public static void Run()
    {
        int[] sizes = {10, 100, 1000, 10000, 100000};

        const int trials = 10;
        
        Console.WriteLine("Running performance tests...");
        Console.WriteLine();
        
        WarmUpJit();

        foreach (int size in sizes)
        {
            Console.WriteLine($"Running performance test for size {size}...");

            MeasureEnqueue(size, trials);
            MeasureDequeue(size, trials);
            MeasurePeek(size, trials);
            MeasureContains(size, trials);
        }
    }

    private static void WarmUpJit()
    {
        var q = new LlQueue<int>();
        q.Enqueue(1);
        q.Peek();
        q.Contains(1);
        q.Dequeue();
        
    }

    

    private static void MeasureEnqueue(int size, int trials)
    {
        long totalTicks = 0;

        for (int i = 0; i < trials; i++)
        {
            LlQueue<int> queue = CreatePreloadedQueue(size);
            Stopwatch sw = new Stopwatch();
            sw.Start();
            queue.Enqueue(999999999);
            sw.Stop();
            
            totalTicks += sw.ElapsedTicks;
        }
        Console.WriteLine($"Enqueue: {totalTicks / trials} ticks");
    }
    
    private static void MeasureDequeue(int size, int trials)
    {
        long totalTicks = 0;
        
        for (int i = 0; i < trials; i++)
        {
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            Stopwatch sw = new Stopwatch();
            sw.Start();
            queue.Dequeue();
            sw.Stop();
            
            totalTicks += sw.ElapsedTicks;
        }
        Console.WriteLine($"Dequeue: {totalTicks / trials} ticks");
    }
    
    private static void MeasurePeek(int size, int trials)
    {
        long totalTicks = 0;
        
        for (int i = 0; i < trials; i++)
        {
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            Stopwatch sw = new Stopwatch();
            sw.Start();
            queue.Peek();
            sw.Stop();
            
            totalTicks += sw.ElapsedTicks;
        }
        Console.WriteLine($"Peek: {totalTicks / trials} ticks");
    }
    
    private static void MeasureContains(int size, int trials)
    {
        long totalTicks = 0;
        
        for (int i = 0; i < trials; i++)
        {
            LlQueue<int> queue = CreatePreloadedQueue(size);

            int target = -1;
            
            Stopwatch sw = new Stopwatch();
            sw.Start();
            queue.Contains(target);
            sw.Stop();
            
            totalTicks += sw.ElapsedTicks;
        }
        Console.WriteLine($"Contains: {totalTicks / trials} ticks");
    }
    
    private static LlQueue<int> CreatePreloadedQueue(int size)
    {
        var q = new LlQueue<int>();
        for (int i = 0; i < size; i++)
            q.Enqueue(i);

        return q;
    }
}