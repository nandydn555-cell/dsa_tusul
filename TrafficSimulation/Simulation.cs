using System;

namespace TrafficSimulation;

public sealed record SimulationSettings(
    int Seed, int Green, int Yellow, int Red, double North, double East, double South, double West)
{
    public static SimulationSettings Default { get; } = new(42, 5, 2, 1, 0.3, 0.3, 0.3, 0.3);

    internal double Probability(int direction) => direction switch
    {
        0 => North,
        1 => East,
        2 => South,
        3 => West,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    internal void Validate()
    {
        if (Green is < 1 or > 1000 || Yellow is < 1 or > 1000 || Red is < 1 or > 1000)
        {
            throw new ArgumentOutOfRangeException(nameof(Green), "Light durations must be between 1 and 1000.");
        }

        for (int direction = 0; direction < MovementGraph.Directions; direction++)
        {
            double probability = Probability(direction);
            if (!double.IsFinite(probability) || probability is < 0 or > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(North), "Arrival probabilities must be between 0 and 1.");
            }
        }
    }
}

public enum Light { Red, Yellow, Green }

public readonly record struct DirectionStatus(
    Light Light, bool Closed, int Straight, int Right, int Left, int Passed, long PassedWait, long QueueSeconds)
{
    public int Waiting => Straight + Right + Left;
    public double AveragePassedWait => Passed == 0 ? 0 : (double)PassedWait / Passed;
}

public sealed class Simulation
{
    private readonly CarQueue[,] lanes = new CarQueue[MovementGraph.Directions, MovementGraph.Turns];
    private readonly MovementGraph graph = new();
    private readonly int[] passed = new int[MovementGraph.Directions];
    private readonly long[] passedWait = new long[MovementGraph.Directions];
    private readonly long[] queueSeconds = new long[MovementGraph.Directions];
    private Accident[] accidents = [];
    private readonly Random random;
    private int nextId = 1;
    private int activeDirection = MovementGraph.Directions - 1;
    private Light phase = Light.Red;

    public SimulationSettings Settings { get; }
    public int StepNumber { get; private set; }
    public int Remaining { get; private set; }

    public Simulation(SimulationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.Validate();
        Settings = settings;
        random = new Random(settings.Seed);
        for (int direction = 0; direction < MovementGraph.Directions; direction++)
        {
            for (int turn = 0; turn < MovementGraph.Turns; turn++)
            {
                lanes[direction, turn] = new CarQueue();
            }
        }
    }

    public void SetAccidents(AccidentStack schedule) => SetAccidents(schedule.Snapshot());

    internal void SetAccidents(Accident[] schedule) => accidents = schedule;

    public Car AddCar(Direction direction, Turn turn)
    {
        MovementGraph.ExitFor(direction, turn); // Validate the lane before assigning an ID.
        return AddCar((int)direction, (int)turn, checked(StepNumber + 1));
    }

    public bool ContainsCar(int id)
    {
        foreach (CarQueue lane in lanes)
        {
            if (lane.ContainsId(id))
            {
                return true;
            }
        }

        return false;
    }

    public DirectionStatus GetStatus(Direction direction)
    {
        int index = MovementGraph.Index(direction);
        return new DirectionStatus(
            index == activeDirection ? phase : Light.Red,
            graph.IsClosed(direction),
            lanes[index, (int)Turn.Straight].Count,
            lanes[index, (int)Turn.Right].Count,
            lanes[index, (int)Turn.Left].Count,
            passed[index], passedWait[index], queueSeconds[index]);
    }

    public void Step()
    {
        StepNumber = checked(StepNumber + 1);
        for (int direction = 0; direction < MovementGraph.Directions; direction++)
        {
            if (random.NextDouble() < Settings.Probability(direction))
            {
                AddCar(direction, random.Next(MovementGraph.Turns), StepNumber);
            }

            graph.SetClosed((Direction)direction, false);
        }

        foreach (Accident accident in accidents)
        {
            if (accident.IsActiveAt(StepNumber))
            {
                graph.SetClosed(accident.Direction, true);
            }
        }

        UpdateLight();
        if (phase == Light.Green)
        {
            PassCars();
        }

        for (int direction = 0; direction < MovementGraph.Directions; direction++)
        {
            queueSeconds[direction] += GetStatus((Direction)direction).Waiting;
        }
    }

    private Car AddCar(int direction, int turn, int arrivalStep)
    {
        var car = new Car(nextId, arrivalStep);
        nextId = checked(nextId + 1);
        lanes[direction, turn].Enqueue(car);
        return car;
    }

    private void UpdateLight()
    {
        if (Remaining > 0)
        {
            Remaining--;
        }

        if (phase == Light.Green && (Remaining == 0 || !graph.HasOpenMovement((Direction)activeDirection)))
        {
            phase = Light.Yellow;
            Remaining = Settings.Yellow;
        }
        else if (phase == Light.Yellow && Remaining == 0)
        {
            phase = Light.Red;
            Remaining = Settings.Red;
        }
        else if (phase == Light.Red && Remaining == 0)
        {
            for (int offset = 1; offset <= MovementGraph.Directions; offset++)
            {
                int candidate = (activeDirection + offset) % MovementGraph.Directions;
                if (graph.HasOpenMovement((Direction)candidate))
                {
                    activeDirection = candidate;
                    phase = Light.Green;
                    Remaining = Settings.Green;
                    return;
                }
            }
        }
    }

    private void PassCars()
    {
        for (int turn = 0; turn < MovementGraph.Turns; turn++)
        {
            if (graph.CanMove((Direction)activeDirection, (Turn)turn) &&
                lanes[activeDirection, turn].TryDequeue(out Car? car))
            {
                passed[activeDirection]++;
                passedWait[activeDirection] += StepNumber - car.ArrivalStep;
            }
        }
    }
}
