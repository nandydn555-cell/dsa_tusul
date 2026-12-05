using System;
using System.Globalization;
using System.Threading;

namespace TrafficSimulation;

internal static class SimulatorConsole
{
    public static int Run(string[] args)
    {
        try
        {
            switch (args)
            {
                case []:
                    Interactive();
                    return 0;
                case ["--demo"]:
                    Demo(SimulationSettings.Default.Seed);
                    return 0;
                case ["--demo", var seed]:
                    Demo(Integer(seed, "seed"));
                    return 0;
                default:
                    Console.Error.WriteLine("Usage: no arguments for the menu, --demo [seed], or --queue-demo.");
                    return 2;
            }
        }
        catch (ArgumentException error)
        {
            Console.Error.WriteLine(error.Message);
            return 2;
        }
    }

    private static void Interactive()
    {
        var schedule = new AccidentStack();
        var simulation = new Simulation(SimulationSettings.Default);
        PrintHelp();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                return;
            }

            string[] words = line.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            try
            {
                switch (words)
                {
                    case []:
                        break;
                    case ["quit"]:
                        return;
                    case ["help"]:
                        PrintHelp();
                        break;
                    case ["status"]:
                        PrintStatus(simulation);
                        break;
                    case ["step"]:
                        Advance(simulation, 1);
                        PrintStatus(simulation);
                        break;
                    case ["run", var count]:
                        Advance(simulation, Integer(count, "steps", 1, 100000));
                        PrintStatus(simulation);
                        break;
                    case ["start", var count]:
                        Animate(simulation, Integer(count, "steps", 1, 1000));
                        break;
                    case ["reset"]:
                        simulation = new Simulation(simulation.Settings);
                        simulation.SetAccidents(schedule);
                        PrintStatus(simulation);
                        break;
                    case ["setup", var seed, var green, var yellow, var red, var north, var east, var south, var west]:
                        simulation = new Simulation(new SimulationSettings(
                            Integer(seed, "seed"), Integer(green, "green", 1, 1000),
                            Integer(yellow, "yellow", 1, 1000), Integer(red, "red", 1, 1000),
                            Probability(north), Probability(east), Probability(south), Probability(west)));
                        simulation.SetAccidents(schedule);
                        PrintStatus(simulation);
                        break;
                    case ["add", var direction, var turn]:
                        Direction from = Approach(direction);
                        Turn lane = Movement(turn);
                        Car car = simulation.AddCar(from, lane);
                        Console.WriteLine($"Added car {car.Id}: {from} {lane} -> {MovementGraph.ExitFor(from, lane)}");
                        break;
                    case ["find", var id]:
                        Console.WriteLine(simulation.ContainsCar(Integer(id, "car ID", 1))
                            ? "The car is waiting."
                            : "No waiting car has that ID.");
                        break;
                    case ["accident", var direction, var start, var duration]:
                        var accident = new Accident(Approach(direction),
                            Integer(start, "start step", checked(simulation.StepNumber + 1)), Integer(duration, "duration", 1));
                        schedule.Push(accident);
                        simulation.SetAccidents(schedule);
                        Console.WriteLine($"Scheduled {accident.Direction} closure at step {accident.StartStep} for {accident.Duration} step(s).");
                        break;
                    case ["undo"]:
                        UndoAccident(simulation, schedule);
                        break;
                    case ["compare", var steps, var first, var second, .. var more]:
                        var candidates = new int[words.Length - 2];
                        candidates[0] = Integer(first, "green time", 1, 1000);
                        candidates[1] = Integer(second, "green time", 1, 1000);
                        for (int index = 0; index < more.Length; index++)
                        {
                            candidates[index + 2] = Integer(more[index], "green time", 1, 1000);
                        }
                        Compare(simulation.Settings, schedule, Integer(steps, "steps", 1, 100000), candidates);
                        break;
                    default:
                        Console.WriteLine("Invalid command or arguments. Type help for examples.");
                        break;
                }
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
            }
        }
    }

    private static void Demo(int seed)
    {
        SimulationSettings settings = SimulationSettings.Default with { Seed = seed };
        var schedule = new AccidentStack();
        schedule.Push(new Accident(Direction.North, 3, 4));
        var simulation = new Simulation(settings);
        simulation.SetAccidents(schedule);
        Console.WriteLine($"Demo seed {seed} | North accident on steps 3–6");

        simulation.AddCar(Direction.North, Turn.Straight);
        simulation.AddCar(Direction.North, Turn.Right);
        simulation.AddCar(Direction.North, Turn.Left);
        PrintStatus(simulation);
        Advance(simulation, 3);
        Car waiting = simulation.AddCar(Direction.North, Turn.Left);
        Console.WriteLine($"Added car {waiting.Id} to North / Left during the closure.");
        Advance(simulation, 1);
        PrintStatus(simulation);
        Advance(simulation, 3);
        PrintStatus(simulation);
        Advance(simulation, 93);
        PrintStatus(simulation);
        Compare(settings, schedule, 100, [3, 5, 8]);
    }

    private static void Advance(Simulation simulation, int steps)
    {
        for (int index = 0; index < steps; index++)
        {
            simulation.Step();
        }
    }

    private static void Animate(Simulation simulation, int steps)
    {
        Console.WriteLine("Press P to pause.");
        for (int index = 0; index < steps; index++)
        {
            if (!Console.IsInputRedirected && Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.P)
            {
                break;
            }

            simulation.Step();
            PrintStatus(simulation);
            if (!Console.IsInputRedirected && index + 1 < steps)
            {
                Thread.Sleep(250);
            }
        }

        Console.WriteLine($"Paused at step {simulation.StepNumber}.");
    }

    private static void UndoAccident(Simulation simulation, AccidentStack schedule)
    {
        if (!schedule.TryPeek(out Accident? next) || next.StartStep <= simulation.StepNumber)
        {
            Console.WriteLine("No unstarted accident at the top of the schedule. Reset to edit earlier accidents.");
            return;
        }

        schedule.TryPop(out _);
        simulation.SetAccidents(schedule);
        Console.WriteLine($"Removed {next.Direction} closure scheduled for step {next.StartStep}.");
    }

    private static void PrintStatus(Simulation simulation)
    {
        Console.WriteLine($"\nStep {simulation.StepNumber} | Seed {simulation.Settings.Seed} | Phase seconds {simulation.Remaining}");
        Console.WriteLine("Approach  Light   Road      Straight  Right  Left  Waiting  Passed  Avg wait (s)");
        for (int index = 0; index < MovementGraph.Directions; index++)
        {
            var direction = (Direction)index;
            DirectionStatus status = simulation.GetStatus(direction);
            string road = status.Closed ? "Closed" : "Open";
            Console.WriteLine(FormattableString.Invariant(
                $"{direction,-9} {status.Light,-7} {road,-8} {status.Straight,8} {status.Right,6} {status.Left,5} {status.Waiting,8} {status.Passed,7} {status.AveragePassedWait,13:F2}"));
        }
    }

    private static void Compare(SimulationSettings settings, AccidentStack schedule, int steps, int[] greens)
    {
        var optimizer = new TimingOptimizer(settings, schedule, steps);
        TimingResult best = optimizer.Evaluate(greens[0]);
        Console.WriteLine($"\nGreen-time comparison | {steps} steps | Seed {settings.Seed} | Random arrivals only");
        Console.WriteLine("Green(s)  Passed  Waiting  Avg queue time per arrival(s)");
        foreach (int green in greens)
        {
            TimingResult result = optimizer.Evaluate(green);
            if (result.QueueSeconds < best.QueueSeconds)
            {
                best = result;
            }

            Console.WriteLine(FormattableString.Invariant(
                $"{result.Green,8} {result.Passed,7} {result.Waiting,8} {result.AverageWait,30:F2}"));
        }

        Console.WriteLine($"Lowest accumulated wait among tested settings: {best.Green}s green.");
    }

    private static int Integer(string value, string name, int min = int.MinValue, int max = int.MaxValue)
    {
        if (!int.TryParse(value, CultureInfo.InvariantCulture, out int parsed) || parsed < min || parsed > max)
        {
            throw new ArgumentException($"{name} must be an integer between {min} and {max}.");
        }

        return parsed;
    }

    private static double Probability(string value)
    {
        if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double probability) ||
            !double.IsFinite(probability) || probability is < 0 or > 1)
        {
            throw new ArgumentException("Probabilities must be between 0 and 1, for example 0.3.");
        }

        return probability;
    }

    private static Direction Approach(string value) => value switch
    {
        "n" or "north" => Direction.North,
        "e" or "east" => Direction.East,
        "s" or "south" => Direction.South,
        "w" or "west" => Direction.West,
        _ => throw new ArgumentException("Use N, E, S, or W for the approach.")
    };

    private static Turn Movement(string value) => value switch
    {
        "straight" => Turn.Straight,
        "right" => Turn.Right,
        "left" => Turn.Left,
        _ => throw new ArgumentException("Use straight, right, or left for the turn.")
    };

    private static void PrintHelp()
    {
        Console.WriteLine("""
            status                                 Show lights, lanes and counts
            setup 42 5 2 1 0.3 0.3 0.3 0.3        Seed, green/yellow/red, N/E/S/W arrival rates
            add N left                             Queue a car in an approach and lane
            find 1                                 Find a waiting car by its ID
            accident N 3 4                         Close North on steps 3 through 6
            undo                                   Remove the last unstarted accident
            step | run 100 | start 20              Advance once, in a batch, or with P to pause
            reset                                  Restart with the same settings and accident schedule
            compare 100 3 5 8                      Trial green times with the same seed and closures
            help | quit                            Show commands or exit
            """);
    }
}
