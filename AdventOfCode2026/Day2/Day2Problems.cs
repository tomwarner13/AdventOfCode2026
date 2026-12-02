namespace AdventOfCode2026.Day2;

using Util;

public class Day2Problems : Problems
{
  protected override int Day => 2;

  private const string Waypoints = "roygbv";
  private int _currentWaypoint;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var distanceTraveled = 0;
    var program = input[0];

    foreach (var nextDest in program)
    {
      do
      {
        distanceTraveled++;
        MoveOneWaypoint();
      } while (Waypoints[_currentWaypoint] != nextDest);
    }

    //reset since we're using the same class again
    _currentWaypoint = 0;
    
    return distanceTraveled.ToString();
  }

  public char MoveOneWaypoint()
  {
    _currentWaypoint++;
    _currentWaypoint %= Waypoints.Length;
    return Waypoints[_currentWaypoint];
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  protected override string TestInput => "obbvb";
}