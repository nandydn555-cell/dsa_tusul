using System;
using System.Diagnostics.CodeAnalysis;

namespace TrafficSimulation;

public sealed class CarQueue
{
    private Node? head;
    private Node? tail;

    public int Count { get; private set; }

    public void Enqueue(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        var node = new Node(car);
        if (tail is null)
        {
            head = node;
        }
        else
        {
            tail.Next = node;
        }

        tail = node;
        Count++;
    }

    public bool TryDequeue([NotNullWhen(true)] out Car? car)
    {
        if (head is null)
        {
            car = null;
            return false;
        }

        car = head.Car;
        head = head.Next;
        if (head is null)
        {
            tail = null;
        }

        Count--;
        return true;
    }

    private sealed class Node(Car car)
    {
        public Car Car { get; } = car;
        public Node? Next { get; set; }
    }
}
