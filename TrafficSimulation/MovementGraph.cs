using System;

namespace TrafficSimulation;

public enum Direction { North, East, South, West }
public enum Turn { Straight, Right, Left }

public sealed class MovementGraph
{
    public const int Directions = 4;
    public const int Turns = 3;

    // Vertices 0–3 are approaches and 4–7 are exits.
    private readonly bool[,] edges = new bool[Directions * 2, Directions * 2];
    private readonly bool[] closures = new bool[Directions];

    public MovementGraph()
    {
        for (int direction = 0; direction < Directions; direction++)
        {
            for (int turn = 0; turn < Turns; turn++)
            {
                SetMovement((Direction)direction, (Turn)turn, true);
            }
        }
    }

    public static Direction ExitFor(Direction from, Turn turn)
    {
        int approach = Index(from);
        int offset = turn switch
        {
            Turn.Straight => 2,
            Turn.Right => 3,
            Turn.Left => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(turn))
        };
        return (Direction)((approach + offset) % Directions);
    }

    public void SetMovement(Direction from, Turn turn, bool allowed) =>
        edges[Index(from), Directions + (int)ExitFor(from, turn)] = allowed;

    public void SetClosed(Direction from, bool closed) => closures[Index(from)] = closed;

    public bool IsClosed(Direction from) => closures[Index(from)];

    public bool CanMove(Direction from, Turn turn)
    {
        int approach = Index(from);
        int exit = Directions + (int)ExitFor(from, turn);
        return !closures[approach] && edges[approach, exit];
    }

    public bool HasOpenMovement(Direction from)
    {
        for (int turn = 0; turn < Turns; turn++)
        {
            if (CanMove(from, (Turn)turn))
            {
                return true;
            }
        }

        return false;
    }

    internal static int Index(Direction direction)
    {
        if ((uint)direction >= Directions)
        {
            throw new ArgumentOutOfRangeException(nameof(direction));
        }

        return (int)direction;
    }
}
