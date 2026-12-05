using System;

namespace TrafficSimulation;

public readonly record struct TimingResult(int Green, int Passed, int Waiting, long QueueSeconds)
{
    public double AverageWait => Passed + Waiting == 0 ? 0 : (double)QueueSeconds / (Passed + Waiting);
}

public sealed class TimingOptimizer(SimulationSettings settings, AccidentStack schedule, int steps)
{
    private readonly ResultHashTable results = new();
    private readonly Accident[] accidents = schedule.Snapshot();

    public TimingResult Evaluate(int green)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(steps, 1);
        if (results.TryGet(green, out TimingResult result))
        {
            return result;
        }

        var simulation = new Simulation(settings with { Green = green });
        simulation.SetAccidents(accidents);
        for (int step = 0; step < steps; step++)
        {
            simulation.Step();
        }

        int waiting = 0;
        int passed = 0;
        long queueSeconds = 0;
        for (int direction = 0; direction < MovementGraph.Directions; direction++)
        {
            DirectionStatus status = simulation.GetStatus((Direction)direction);
            waiting += status.Waiting;
            passed += status.Passed;
            queueSeconds += status.QueueSeconds;
        }

        result = new TimingResult(green, passed, waiting, queueSeconds);
        results.Set(result);
        return result;
    }
}

public sealed class ResultHashTable
{
    private readonly Node?[] buckets = new Node?[17];

    public void Set(TimingResult result)
    {
        int index = Bucket(result.Green);
        for (var node = buckets[index]; node is not null; node = node.Next)
        {
            if (node.Value.Green == result.Green)
            {
                node.Value = result;
                return;
            }
        }

        buckets[index] = new Node(result, buckets[index]);
    }

    public bool TryGet(int green, out TimingResult result)
    {
        for (var node = buckets[Bucket(green)]; node is not null; node = node.Next)
        {
            if (node.Value.Green == green)
            {
                result = node.Value;
                return true;
            }
        }

        result = default;
        return false;
    }

    private int Bucket(int green) => (int)(unchecked((uint)green) % (uint)buckets.Length);

    private sealed class Node(TimingResult value, Node? next)
    {
        public TimingResult Value { get; set; } = value;
        public Node? Next { get; } = next;
    }
}
