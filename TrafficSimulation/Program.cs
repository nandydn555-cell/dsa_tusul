using System;
using TrafficSimulation;

Console.WriteLine("DSA221 · Traffic Simulation · Variant B");

if (args is ["--queue-demo"])
{
    Console.WriteLine("CarQueue demo");

    var queue = new CarQueue();
    ShowDequeue(queue);

    ShowEnqueue(queue, new Car(101, 1));
    ShowEnqueue(queue, new Car(102, 2));
    ShowDequeue(queue);
    ShowDequeue(queue);

    ShowEnqueue(queue, new Car(103, 3));
    ShowDequeue(queue);
}
else
{
    Environment.ExitCode = SimulatorConsole.Run(args);
}

static void ShowEnqueue(CarQueue queue, Car car)
{
    queue.Enqueue(car);
    Console.WriteLine($"Added car {car.Id}. Waiting: {queue.Count}");
}

static void ShowDequeue(CarQueue queue)
{
    if (queue.TryDequeue(out var car))
    {
        Console.WriteLine($"Removed car {car.Id}. Waiting: {queue.Count}");
    }
    else
    {
        Console.WriteLine($"Queue is empty. Waiting: {queue.Count}");
    }
}
