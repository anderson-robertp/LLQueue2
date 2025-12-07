using LLQueue2;

namespace LLQueueTest;

using NUnit.Framework;
using System;

// Unit Tests for the LLQueue class
public class Tests
{
    // Fields
    private LlQueue<int> _queue;
    
    [SetUp]
    // Runs before each test
    public void Setup()
    {
        _queue = new LlQueue<int>();
    }

    /// <summary>
    /// Tests the <see cref="LlQueue{T}.Enqueue(T)"/> method of the <see cref="LlQueue{T}"/> class.
    /// Verifies that items are correctly added to the queue and updates its size.
    /// Ensures that the queue contains the added elements after calling the method.
    /// Expected running time: O(1)
    /// Expected Results: The queue size is updated to 3 and contains the element 2.
    /// </summary>
    [Test]
    public void EnqueueTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        _queue.Enqueue(3);
        Assert.That(_queue.Size, Is.EqualTo(3));
        Assert.That(_queue.Contains(2), Is.True);
    }

    /// <summary>
    /// Tests the <see cref="LlQueue{T}.Dequeue()"/> method of the <see cref="LlQueue{T}"/> class.
    /// Verifies that items are removed in the correct order (FIFO) and the queue size is updated accordingly.
    /// Ensures that an exception is thrown when attempting to dequeue from an empty queue.
    /// Expected running time: O(1)
    /// Expected Results: The First item in the queue, 1, is removed and returned.
    /// The queue size is updated to 2.
    /// The remaining items in the queue are removed, and the queue size is updated to 1.
    /// The queue is empty, and attempting to dequeue an item throws an exception.
    /// </summary>
    [Test]
    public void DequeueTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        _queue.Enqueue(3);
        Assert.That(_queue.Dequeue(), Is.EqualTo(1));
        Assert.That(_queue.Size, Is.EqualTo(2));
        _queue.Dequeue();
        _queue.Dequeue();
        Assert.Throws<InvalidOperationException>(() => _queue.Dequeue());
    }

    /// <summary>
    /// Tests the <see cref="LlQueue{T}.Peek()"/> method of the <see cref="LlQueue{T}"/> class.
    /// Verifies that the method returns the item at the front of the queue without removing it,
    /// and that the queue size remains unchanged.
    /// Ensures consistent behavior after enqueueing, dequeueing, and when the queue is empty.
    /// Expected running time: O(1)
    /// Expected Results: The front element of the queue is returned correctly,
    /// the queue size remains unchanged, and an exception is thrown if the queue is empty.
    /// </summary>
    [Test]
    public void PeekTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        Assert.That(_queue.Peek(), Is.EqualTo(1));
        Assert.That(_queue.Size, Is.EqualTo(2));
        _queue.Dequeue();
        Assert.That(_queue.Peek(), Is.EqualTo(2));
        Assert.That(_queue.Size, Is.EqualTo(1));
        _queue.Dequeue();
        Assert.Throws<InvalidOperationException>(() => _queue.Peek());
    }

    /// <summary>
    /// Tests the <see cref="LlQueue{T}.Contains(T)"/> method of the <see cref="LlQueue{T}"/> class.
    /// Verifies that the method accurately identifies whether a specified item exists in the queue.
    /// Ensures that the method returns true for items currently in the queue and false for items not present.
    /// Expected running time: O(n)
    /// Expected Results: Returns true when checking for an existing item and false for a nonexistent item.
    /// </summary>
    [Test]
    public void ContainsTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        Assert.That(_queue.Contains(2), Is.True);
        Assert.That(_queue.Contains(3), Is.False);
    }
}