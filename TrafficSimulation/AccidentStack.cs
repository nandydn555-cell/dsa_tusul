using System;
using System.Diagnostics.CodeAnalysis;

namespace TrafficSimulation;

public sealed record Accident(Direction Direction, int StartStep, int Duration)
{
    public bool IsActiveAt(int step) => step >= StartStep && step - StartStep < Duration;
}

public sealed class AccidentStack
{
    private Node? top;

    public int Count { get; private set; }

    public void Push(Accident accident)
    {
        ArgumentNullException.ThrowIfNull(accident);
        MovementGraph.Index(accident.Direction);
        ArgumentOutOfRangeException.ThrowIfLessThan(accident.StartStep, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(accident.Duration, 1);

        top = new Node(accident, top);
        Count++;
    }

    public bool TryPeek([NotNullWhen(true)] out Accident? accident)
    {
        accident = top?.Value;
        return accident is not null;
    }

    public bool TryPop([NotNullWhen(true)] out Accident? accident)
    {
        if (top is null)
        {
            accident = null;
            return false;
        }

        accident = top.Value;
        top = top.Next;
        Count--;
        return true;
    }

    public Accident[] Snapshot()
    {
        var result = new Accident[Count];
        int index = Count;
        for (var node = top; node is not null; node = node.Next)
        {
            result[--index] = node.Value;
        }

        return result;
    }

    private sealed record Node(Accident Value, Node? Next);
}
