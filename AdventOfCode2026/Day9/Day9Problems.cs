namespace AdventOfCode2026.Day9;

using Util;

public class Day9Problems : Problems
{
  protected override int Day => 9;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var xBound = input[0].Length;
    var yBound = input.Length;
    var mainboard = new Dictionary<GridPoint, char>();

    for (var y = 0; y < yBound; y++)
    {
      for (var x = 0; x < xBound; x++)
      {
        if(input[y][x] != '.') mainboard[new(x, y)] = input[y][x];
      }
    }
    
    var discoveredTraces = new Dictionary<GridPoint, char>();
    do
    {
      foreach (var point in mainboard)
      {
        var knownConnections = new HashSet<GridPoint>();
        var potentialConnections = new HashSet<GridPoint>();
        foreach (var neighbor in point.Key.GetCardinalNeighbors())
        {
          if (mainboard.TryGetValue(neighbor, out var neighboringTrace))
          {
            
          }
          else
          {
            potentialConnections.Add(neighbor);
          }
        }
        //check all valid neighbors for definite traces; add them if so
        //2 possible cases: neighbor has exactly 2 known connections (like a | above and a - right)
        //or neighbor has exactly 2 potential connections (like a F left and . above)
      }
    } while (discoveredTraces.Any());
    
    throw new NotImplementedException();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }
  
  protected override string TestInput => """
                                         ..........
                                         .|.F..|...
                                         ..|....-..
                                         ...L.F-..J
                                         L...#...-.
                                         .....-...|
                                         ..7#L..|..
                                         |.........
                                         ..||..-.-.
                                         ..........
                                         """;
}