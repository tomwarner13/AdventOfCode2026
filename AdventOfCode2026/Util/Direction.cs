// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
namespace AdventOfCode2026.Util;

public enum Direction
{
  Up,
  Down,
  Left,
  Right
}

public static class DirectionExtensions
{
  extension(Direction direction)
  {
    public Direction TurnLeft()
      => direction switch
      {
        Direction.Up => Direction.Left,
        Direction.Left => Direction.Down,
        Direction.Down => Direction.Right,
        Direction.Right => Direction.Up,
        _ => throw new ThisShouldNeverHappenException(nameof(direction))
      };

    public Direction TurnRight()
      => direction switch
      {
        Direction.Up => Direction.Right,
        Direction.Left => Direction.Up,
        Direction.Down => Direction.Left,
        Direction.Right => Direction.Down,
        _ => throw new ThisShouldNeverHappenException(nameof(direction))
      };

    public Direction TurnAround()
      => direction switch
      {
        Direction.Up => Direction.Down,
        Direction.Left => Direction.Right,
        Direction.Down => Direction.Up,
        Direction.Right => Direction.Left,
        _ => throw new ThisShouldNeverHappenException(nameof(direction))
      };
  }
}