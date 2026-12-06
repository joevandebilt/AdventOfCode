namespace AdventOfCode.Shared.Enums;
public enum Direction
{
    Up,
    Down,
    Left,
    Right,
    North,
    East,
    South,
    West,
}

public static class DirectionUtils
{
    public static Direction RotateClockwise(this Direction dir)
    {
        return dir switch
        {
            Direction.Up => Direction.Right,
            Direction.Right => Direction.Down,
            Direction.Down => Direction.Left,
            Direction.Left => Direction.Up,
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            _ => throw new ArgumentOutOfRangeException("Invalid direction")
        };
    }

    public static Direction RotateAntiClockwise(this Direction dir)
    {
        return dir switch
        {
            Direction.Up => Direction.Left,
            Direction.Right => Direction.Up,
            Direction.Down => Direction.Right,
            Direction.Left => Direction.Down,
            Direction.North => Direction.West,
            Direction.East => Direction.North,
            Direction.South => Direction.East,
            Direction.West => Direction.South,
            _ => throw new ArgumentOutOfRangeException("Invalid direction")
        };
    }
}