namespace LLQueue2;

using System;
using System.Diagnostics;

/// <summary>
/// Provides performance analysis utilities for testing the execution
/// time of various operations on the LlQueue class. This class measures
/// the average time needed for common queue operations such as Enqueue,
/// Dequeue, Peek, and Contains, for different input sizes and multiple trials.
///
/// Enqueue: Expected running time: O(1)
///     Execution time is consistent for the smaller sizes. When the queue size reaches 100000,
///     the average execution time increases to 3 ticks.
///     This is probably due to the overhead of the LinkedList.AddLast method.
/// 
/// Dequeue: Expected running time: O(1)
///     Execution time is consistent for smaller sizes until the queue size reaches 10000.
///     The average jumps to an average of 9 ticks and then 19 ticks for 100000 elements.
///     This is probably due to the overhead of the LinkedList.RemoveFirst method.
/// 
/// Peek: Expected running time: O(1)
///     Execution time is consistent for smaller sizes until the queue size reaches 10000.
///     The average jumps to an average of 9 ticks and then 13 ticks for 100000 elements.
///     This is probably due to the overhead of the LinkedList.First property.
/// 
/// Contains: Expected running time: O(n)
///     Execution time is consistent with an O(n) search for the target value.
///     Time linearly increases as the queue size increases.
/// </summary>
public static class PerformanceAnalytics
{
    /// <summary>
    /// Executes performance analysis for the LlQueue class by measuring
    /// the average execution time of core queue operations such as Enqueue,
    /// Dequeue, Peek, and Contains. The method runs these performance tests
    /// for a range of input sizes and multiple trials, outputting the results
    /// for analysis.
    /// </summary>
    public static void Run()
    {
        // Test sizes
        int[] sizes = {10, 100, 1000, 10000, 100000};

        // Number of trials
        const int trials = 10;
        
        Console.WriteLine("Running performance tests...");
        Console.WriteLine();
        
        // Warm up JIT
        WarmUpJit();
        
        // Run performance tests
        foreach (int size in sizes)
        {
            Console.WriteLine($"Running performance test for size {size}...");

            MeasureEnqueue(size, trials);
            MeasureDequeue(size, trials);
            MeasurePeek(size, trials);
            MeasureContains(size, trials);
        }
    }
    
    // Warm up JIT by running a few operations
    private static void WarmUpJit()
    {
        var q = new LlQueue<int>();
        q.Enqueue(1);
        q.Peek();
        q.Contains(1);
        q.Dequeue();
        
    }


    /// <summary>
    /// Measures the average execution time to perform an Enqueue operation
    /// on an instance of the LlQueue class. The method enqueues a single item
    /// onto the queue multiple times, using the specified number of trials,
    /// and calculates the average execution time in ticks.
    /// </summary>
    /// <param name="size">The number of items to preload into the queue before testing.</param>
    /// <param name="trials">The number of trials to execute the Enqueue operation for performance measurement.</param>
    private static void MeasureEnqueue(int size, int trials)
    {
        // declare variables for tracking total ticks
        long totalTicks = 0;
        
        // Enqueue a single item multiple times
        for (int i = 0; i < trials; i++)
        {
            // Create a queue of the specified size
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            // Start timing
            Stopwatch sw = new Stopwatch();
            sw.Start();
            
            // Enqueue a single item
            queue.Enqueue(999999999);
            
            // Stop timing
            sw.Stop();
            
            // Accumulate total ticks
            totalTicks += sw.ElapsedTicks;
        }
        // Print average ticks
        Console.WriteLine($"Enqueue: {totalTicks / trials} ticks");
    }

    /// <summary>
    /// Measures the performance of the Dequeue operation in the LlQueue class by calculating
    /// the average execution time over a specified number of trials for a given queue size.
    /// The method initializes and preloads a queue of the given size, performs the Dequeue operation,
    /// and collects timing data using high-resolution measurement tools.
    /// </summary>
    /// <param name="size">The number of elements to preload into the queue before measuring the Dequeue operation.</param>
    /// <param name="trials">The number of times the Dequeue operation should be measured to calculate an average execution time.</param>
    private static void MeasureDequeue(int size, int trials)
    {
        // declare variables for tracking total ticks
        long totalTicks = 0;

        // Dequeue multiple times
        for (int i = 0; i < trials; i++)
        {
            // Create a queue of the specified size
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            // Start timing
            Stopwatch sw = new Stopwatch();
            sw.Start();
            
            // Dequeue an item
            queue.Dequeue();
            
            // Stop timing
            sw.Stop();
            
            // Accumulate total ticks
            totalTicks += sw.ElapsedTicks;
        }
        // Print average ticks
        Console.WriteLine($"Dequeue: {totalTicks / trials} ticks");
    }

    /// <summary>
    /// Measures the average execution time of the Peek operation on the LlQueue class.
    /// This method preloads the queue with the specified number of elements, executes
    /// the Peek operation, and records the time taken for multiple trials to calculate
    /// the average ticks required for the operation.
    /// </summary>
    /// <param name="size">The number of elements to preload into the queue before measuring the Peek operation.</param>
    /// <param name="trials">The number of trials to execute the Peek operation to compute an average execution time.</param>
    private static void MeasurePeek(int size, int trials)
    {
        // declare variables for tracking total ticks
        long totalTicks = 0;
        
        // Peek multiple times
        for (int i = 0; i < trials; i++)
        {
            // Create a queue of the specified size
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            // Start timing
            Stopwatch sw = new Stopwatch();
            sw.Start();
            
            // Peek an item
            queue.Peek();
            
            // Stop timing
            sw.Stop();
            
            // Accumulate total ticks
            totalTicks += sw.ElapsedTicks;
        }
        // Print average ticks
        Console.WriteLine($"Peek: {totalTicks / trials} ticks");
    }

    /// <summary>
    /// Measures the average execution time of the Contains operation for the LlQueue class.
    /// This method preloads a queue with a specified number of elements, repeatedly invokes
    /// the Contains method with a target value across multiple trials, and outputs the average
    /// execution time in ticks for performance analysis.
    /// </summary>
    /// <param name="size">The number of elements to preload into the queue before measuring performance.</param>
    /// <param name="trials">The number of trials over which the Contains operation is measured.</param>
    private static void MeasureContains(int size, int trials)
    {
        // declare variables for tracking total ticks
        long totalTicks = 0;
        
        // Invoke Contains multiple times
        for (int i = 0; i < trials; i++)
        {
            // Create a queue of the specified size
            LlQueue<int> queue = CreatePreloadedQueue(size);
            
            // Declare target value
            int target = -1;
            
            // Start timing
            Stopwatch sw = new Stopwatch();
            sw.Start();
            
            // Invoke Contains
            queue.Contains(target);
            
            // Stop timing
            sw.Stop();
            
            // Accumulate total ticks
            totalTicks += sw.ElapsedTicks;
        }
        // Print average ticks
        Console.WriteLine($"Contains: {totalTicks / trials} ticks");
    }

    /// <summary>
    /// Creates a queue of the specified size with preloaded consecutive integers
    /// starting from 0. This utility method is used to initialize a queue for
    /// performance testing of common queue operations such as Enqueue, Dequeue,
    /// Peek, and Contains.
    /// </summary>
    /// <param name="size">The number of elements to preload into the queue.</param>
    /// <returns>An instance of <see cref="LlQueue{T}"/> preloaded with integers
    /// from 0 up to size - 1.</returns>
    private static LlQueue<int> CreatePreloadedQueue(int size)
    {
        // Create a queue of the specified size
        var q = new LlQueue<int>();
        
        // Preload queue with consecutive integers
        for (int i = 0; i < size; i++)
            q.Enqueue(i);
        
        // Return the queue
        return q;
    }
}