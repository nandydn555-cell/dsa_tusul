using System;
using TrafficSimulation;

var queue = new CarQueue();
Check(!queue.TryDequeue(out var missingCar) && missingCar is null && queue.Count == 0, "queue: empty dequeue");
Check(!queue.TryPeek(out missingCar) && missingCar is null, "queue: empty peek");
queue.Enqueue(new Car(101, 1));
queue.Enqueue(new Car(102, 2));
Check(queue.TryPeek(out var first) && first.Id == 101 && queue.TryPeek(out var same) && same == first && queue.Count == 2,
    "queue: repeated peek preserves order and size");
Check(queue.TryDequeue(out first) && first.Id == 101 && queue.TryDequeue(out var second) && second.Id == 102 && queue.Count == 0,
    "queue: FIFO order");
queue.Enqueue(new Car(103, 3));
Check(queue.ContainsId(103) && !queue.ContainsId(101), "queue: search present and absent ID after refill");
var otherQueue = new CarQueue();
otherQueue.Enqueue(new Car(201, 3));
Check(queue.TryDequeue(out var third) && third.Id == 103 && queue.Count == 0 && otherQueue.ContainsId(201),
    "queue: refill after draining and lane independence");

var graph = new MovementGraph();
Check(MovementGraph.ExitFor(Direction.North, Turn.Straight) == Direction.South &&
    MovementGraph.ExitFor(Direction.North, Turn.Right) == Direction.West &&
    MovementGraph.ExitFor(Direction.North, Turn.Left) == Direction.East, "graph: straight, right, and left exits");
graph.SetMovement(Direction.North, Turn.Left, false);
Check(!graph.CanMove(Direction.North, Turn.Left) && graph.HasOpenMovement(Direction.North), "graph: remove one edge");
graph.SetClosed(Direction.North, true);
Check(!graph.HasOpenMovement(Direction.North) && graph.IsClosed(Direction.North), "graph: close approach");
Check(graph.HasOpenMovement(Direction.East), "graph: closure leaves other approaches open");
graph.SetClosed(Direction.North, false);
Check(graph.CanMove(Direction.North, Turn.Right) && !graph.CanMove(Direction.North, Turn.Left),
    "graph: reopening preserves edge restrictions");
graph.SetMovement(Direction.North, Turn.Left, true);
Check(graph.CanMove(Direction.North, Turn.Left), "graph: restore edge");

var stack = new AccidentStack();
Check(!stack.TryPop(out var missingAccident) && missingAccident is null && stack.Count == 0, "stack: empty pop");
Check(!stack.TryPeek(out missingAccident) && stack.Snapshot().Length == 0, "stack: empty peek and snapshot");
var northClosure = new Accident(Direction.North, 1, 2);
var eastClosure = new Accident(Direction.East, 5, 1);
stack.Push(northClosure);
stack.Push(eastClosure);
Check(stack.TryPeek(out var latest) && latest == eastClosure && stack.Count == 2, "stack: peek preserves contents");
Accident[] snapshot = stack.Snapshot();
Check(snapshot.Length == 2 && snapshot[0] == northClosure && snapshot[1] == eastClosure, "stack: snapshot is oldest first");
Check(stack.TryPop(out latest) && latest == eastClosure && stack.TryPop(out var oldest) && oldest == northClosure && stack.Count == 0,
    "stack: LIFO order");
Check(snapshot[1] == eastClosure, "stack: snapshot survives later edits");

var table = new ResultHashTable();
Check(!table.TryGet(3, out _), "hash table: empty search");
var result = new TimingResult(3, 10, 5, 30);
table.Set(result);
Check(table.TryGet(3, out var stored) && stored == result, "hash table: insert and retrieve");
var collision = new TimingResult(20, 11, 4, 25);
table.Set(collision);
Check(table.TryGet(3, out stored) && stored == result && table.TryGet(20, out stored) && stored == collision,
    "hash table: colliding keys");
table.Set(result with { Passed = 12 });
Check(table.TryGet(3, out stored) && stored.Passed == 12, "hash table: duplicate key updates value");
Check(!table.TryGet(37, out _), "hash table: missing key in a populated bucket");

var quiet = new SimulationSettings(42, 1, 1, 1, 0, 0, 0, 0);
var simulation = new Simulation(quiet);
simulation.AddCar(Direction.East, Turn.Right);
simulation.Step();
Check(simulation.GetStatus(Direction.North).Light == Light.Green && simulation.GetStatus(Direction.East).Waiting == 1,
    "simulation: green direction starts and red queue waits");
simulation.Step();
Check(simulation.GetStatus(Direction.North).Light == Light.Yellow, "simulation: yellow transition");
simulation.Step();
Check(simulation.GetStatus(Direction.North).Light == Light.Red && simulation.GetStatus(Direction.East).Light == Light.Red,
    "simulation: all-red interval");
simulation.Step();
DirectionStatus east = simulation.GetStatus(Direction.East);
Check(east.Light == Light.Green && east.Passed == 1 && east.Waiting == 0 && east.PassedWait == 3 && east.QueueSeconds == 3,
    "simulation: car passes with measured wait");

simulation = new Simulation(quiet);
stack.Push(northClosure);
stack.Push(new Accident(Direction.North, 2, 2));
simulation.SetAccidents(stack);
Car left = simulation.AddCar(Direction.North, Turn.Left);
simulation.AddCar(Direction.North, Turn.Straight);
simulation.AddCar(Direction.North, Turn.Right);
simulation.Step();
DirectionStatus north = simulation.GetStatus(Direction.North);
Check(north.Closed && north.Left == 1 && north.Right == 1 && north.Straight == 1 && north.Passed == 0 &&
    simulation.ContainsCar(left.Id) && simulation.GetStatus(Direction.East).Light == Light.Green,
    "simulation: accident blocks three lanes and skips the closed approach");
simulation.Step();
simulation.Step();
Check(simulation.GetStatus(Direction.North).Closed, "simulation: overlapping accidents retain the closure");
simulation.Step();
Check(!simulation.GetStatus(Direction.North).Closed, "simulation: closure expires exactly on schedule");
Advance(simulation, 15);
Check(simulation.GetStatus(Direction.North).Passed == 3 && !simulation.ContainsCar(left.Id),
    "simulation: reopened lanes serve queued cars");

var allClosed = new AccidentStack();
for (int index = 0; index < MovementGraph.Directions; index++)
{
    allClosed.Push(new Accident((Direction)index, 1, 1));
}
simulation = new Simulation(quiet);
simulation.SetAccidents(allClosed);
simulation.Step();
Check(simulation.GetStatus(Direction.North).Light == Light.Red && simulation.GetStatus(Direction.West).Closed,
    "simulation: all closed stays red");
simulation.Step();
Check(simulation.GetStatus(Direction.North).Light == Light.Green, "simulation: all-closed recovery");

simulation = new Simulation(quiet with { North = 1, West = 1 });
simulation.Step();
Check(simulation.GetStatus(Direction.North).Passed == 1 && simulation.GetStatus(Direction.West).Waiting == 1 &&
    simulation.GetStatus(Direction.South).Waiting == 0, "simulation: arrival probability boundaries");

var firstRun = new Simulation(SimulationSettings.Default);
var secondRun = new Simulation(SimulationSettings.Default);
firstRun.SetAccidents(stack);
secondRun.SetAccidents(stack);
Advance(firstRun, 100);
Advance(secondRun, 100);
for (int index = 0; index < MovementGraph.Directions; index++)
{
    Check(firstRun.GetStatus((Direction)index) == secondRun.GetStatus((Direction)index),
        $"simulation: same seed repeats {(Direction)index} results");
}

var optimizer = new TimingOptimizer(SimulationSettings.Default, stack, 100);
TimingResult initial = optimizer.Evaluate(5);
TimingResult alternative = optimizer.Evaluate(8);
Check(initial == optimizer.Evaluate(5) && initial.Green != alternative.Green, "optimizer: repeated key returns the same result");
Check(initial.Passed + initial.Waiting == alternative.Passed + alternative.Waiting,
    "optimizer: candidates experience the same arrivals");
Check(initial.QueueSeconds >= 0 && alternative.QueueSeconds >= 0, "optimizer: valid wait totals");

static void Check(bool condition, string name)
{
    if (!condition)
    {
        throw new InvalidOperationException($"FAIL {name}");
    }

    Console.WriteLine($"PASS {name}");
}

static void Advance(Simulation simulation, int steps)
{
    for (int index = 0; index < steps; index++)
    {
        simulation.Step();
    }
}
