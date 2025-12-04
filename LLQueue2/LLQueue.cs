namespace LLQueue2;

using System;

public class LlQueue<T>
{
    // Fields
    private LinkedList<T> _list;
    
    // Properties
    
    /// <summary>
    /// Gets the number of elements currently contained in the queue.
    /// </summary>
    /// <value>
    /// An integer representing the total count of elements in the queue.
    /// </value>
    public int Size => _list.Count;

    // Constructor
    
    /// <summary>
    /// Represents a generic queue implemented using a linked list.
    /// </summary>
    /// <typeparam name="T">The type of elements in the queue.</typeparam>
    public LlQueue()
    {
        _list = new LinkedList<T>();
    }
    
    // Methods

    /// <summary>
    /// Adds an item to the end of the queue.
    /// Expected running time: O(1)
    /// </summary>
    /// <param name="item">The item to be added to the queue.</param>
    public void Enqueue(T item)
    {
        _list.AddLast(item);
    }

    /// <summary>
    /// Removes and returns the item at the front of the queue.
    /// Expected running time: O(1)
    /// </summary>
    /// <returns>The item at the front of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Dequeue()
    {
        if (_list.Count == 0)
        {
            throw new InvalidOperationException("Queue is empty.");
        }
        T value = _list.First.Value;
        _list.RemoveFirst();
        return value;
    }

    /// <summary>
    /// Returns the item at the front of the queue without removing it.
    /// Expected running time: O(1)
    /// </summary>
    /// <returns>The item at the front of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Peek()
    {
        if (_list.Count == 0)
        {
            throw new InvalidOperationException("Queue is empty.");
        }
        return _list.First.Value;
    }

    /// <summary>
    /// Determines whether the queue contains a specified item.
    /// Expected running time: O(n)
    /// </summary>
    /// <param name="item">The item to locate in the queue.</param>
    /// <returns>
    /// <c>true</c> if the item is found in the queue; otherwise, <c>false</c>.
    /// </returns>
    public bool Contains(T item)
    {
        return _list.Contains(item);
    }
}