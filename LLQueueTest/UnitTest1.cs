using LLQueue2;

namespace LLQueueTest;

using NUnit.Framework;
using System;

public class Tests
{
    private LlQueue<int> _queue;
    [SetUp]
    public void Setup()
    {
        _queue = new LlQueue<int>();
    }

    [Test]
    public void EnqueueTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        _queue.Enqueue(3);
        Assert.That(_queue.Size, Is.EqualTo(3));
        Assert.That(_queue.Contains(2), Is.True);
    }
    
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
    
    [Test]
    public void ContainsTest()
    {
        _queue.Enqueue(1);
        _queue.Enqueue(2);
        Assert.That(_queue.Contains(2), Is.True);
        Assert.That(_queue.Contains(3), Is.False);
    }
}