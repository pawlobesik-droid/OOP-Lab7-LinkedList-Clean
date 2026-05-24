using System.Collections;

namespace Lab7.LinkedList;

/// <summary>
/// Represents a custom doubly linked list for long integer values.
/// </summary>
public sealed class DoublyLinkedLongList : IEnumerable<long>
{
    private Node? _head;
    private Node? _tail;

    /// <summary>
    /// Gets the number of elements in the list.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Gets the value by zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the element.</param>
    /// <returns>The value stored at the specified index.</returns>
    public long this[int index] => GetNode(index).Value;

    /// <summary>
    /// Adds a value to the end of the list.
    /// </summary>
    /// <param name="value">The value to add.</param>
    public void AddLast(long value)
    {
        Node node = new(value);

        if (_tail is null)
        {
            _head = node;
            _tail = node;
        }
        else
        {
            node.Previous = _tail;
            _tail.Next = node;
            _tail = node;
        }

        Count++;
    }

    /// <summary>
    /// Removes the element by zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    public void RemoveAt(int index)
    {
        Node node = GetNode(index);
        RemoveNode(node);
    }

    /// <summary>
    /// Finds the first value that is divisible by the specified divisor.
    /// </summary>
    /// <param name="divisor">The divisor used for checking values.</param>
    /// <returns>The found value or null if such value does not exist.</returns>
    public long? FindFirstMultipleOf(long divisor)
    {
        if (divisor == 0)
        {
            throw new ArgumentException("Divisor cannot be zero.", nameof(divisor));
        }

        foreach (long value in this)
        {
            if (value % divisor == 0)
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>
    /// Calculates the sum of elements located at even positions.
    /// </summary>
    /// <returns>The sum of elements at positions 2, 4, 6 and so on.</returns>
    public long SumAtEvenPositions()
    {
        long sum = 0;
        int position = 1;

        foreach (long value in this)
        {
            if (position % 2 == 0)
            {
                sum += value;
            }

            position++;
        }

        return sum;
    }

    /// <summary>
    /// Creates a new list from values greater than the specified border.
    /// </summary>
    /// <param name="border">The border value.</param>
    /// <returns>A new list containing only values greater than the border.</returns>
    public DoublyLinkedLongList GetValuesGreaterThan(long border)
    {
        DoublyLinkedLongList result = new();

        foreach (long value in this)
        {
            if (value > border)
            {
                result.AddLast(value);
            }
        }

        return result;
    }

    /// <summary>
    /// Removes all elements that are greater than the average value of the list.
    /// </summary>
    /// <returns>The number of removed elements.</returns>
    public int RemoveGreaterThanAverage()
    {
        if (Count == 0)
        {
            return 0;
        }

        double average = this.Average();
        int removedCount = 0;
        Node? current = _head;

        while (current is not null)
        {
            Node? next = current.Next;

            if (current.Value > average)
            {
                RemoveNode(current);
                removedCount++;
            }

            current = next;
        }

        return removedCount;
    }

    /// <summary>
    /// Returns an enumerator that iterates through the list.
    /// </summary>
    /// <returns>An enumerator for list values.</returns>
    public IEnumerator<long> GetEnumerator()
    {
        Node? current = _head;

        while (current is not null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    /// <summary>
    /// Returns an enumerator that iterates through the list.
    /// </summary>
    /// <returns>An enumerator for list values.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Converts list values into a readable string.
    /// </summary>
    /// <returns>A readable representation of the list.</returns>
    public override string ToString()
    {
        return Count == 0 ? "[empty]" : string.Join(" <-> ", this);
    }

    private Node GetNode(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index is outside the list bounds.");
        }

        if (index < Count / 2)
        {
            Node current = _head!;

            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current;
        }

        Node reverseCurrent = _tail!;

        for (int i = Count - 1; i > index; i--)
        {
            reverseCurrent = reverseCurrent.Previous!;
        }

        return reverseCurrent;
    }

    private void RemoveNode(Node node)
    {
        if (node.Previous is null)
        {
            _head = node.Next;
        }
        else
        {
            node.Previous.Next = node.Next;
        }

        if (node.Next is null)
        {
            _tail = node.Previous;
        }
        else
        {
            node.Next.Previous = node.Previous;
        }

        Count--;
    }

    private sealed class Node
    {
        public Node(long value)
        {
            Value = value;
        }

        public long Value { get; }

        public Node? Previous { get; set; }

        public Node? Next { get; set; }
    }
}
