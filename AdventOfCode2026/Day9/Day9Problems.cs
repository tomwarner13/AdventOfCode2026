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
      discoveredTraces.Clear();
      
      foreach (var point in mainboard)
      {
        var knownConnections = new HashSet<GridPoint>();
        var potentialConnections = new HashSet<GridPoint>();
        foreach (var neighbor in point.Key.GetCardinalNeighbors())
        {
          var neighborDirection = neighbor - point.Key; 
          if (mainboard.TryGetValue(neighbor, out var neighboringTrace))
          {
            if (neighborDirection == GridPoint.Up)
            {
              if (neighboringTrace is '|' or '7' or 'F') knownConnections.Add(neighborDirection);
            }
            else if (neighborDirection == GridPoint.Right)
            {
              if(neighboringTrace is '-' or '7' or 'J') knownConnections.Add(neighborDirection);
            }
            else if (neighborDirection == GridPoint.Down)
            {
              if(neighboringTrace is '|' or 'J' or 'L') knownConnections.Add(neighborDirection);
            }
            else if (neighborDirection == GridPoint.Left)
            {
              if(neighboringTrace is '-' or 'F' or 'L') knownConnections.Add(neighborDirection);
            }
          }
          else
          {
            potentialConnections.Add(neighborDirection);
          }

          if (knownConnections.Count == 2)
          {
            if (knownConnections.Contains(GridPoint.Up))
            {
              if (knownConnections.Contains(GridPoint.Right)) discoveredTraces[neighbor] = 'L';
              else if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[neighbor] = '|';
              else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[neighbor] = 'J';
            }
            else if (knownConnections.Contains(GridPoint.Right))
            {
              if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[neighbor] = 'F';
              else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[neighbor] = '-';
            }
            else //must be down and left
            {
              discoveredTraces[neighbor] = '7';
            }
          }
          else if (knownConnections.Count + potentialConnections.Count == 2)
          {
            knownConnections.UnionWith(potentialConnections);
            
            if (knownConnections.Contains(GridPoint.Up))
            {
              if (knownConnections.Contains(GridPoint.Right)) discoveredTraces[neighbor] = 'L';
              else if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[neighbor] = '|';
              else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[neighbor] = 'J';
            }
            else if (knownConnections.Contains(GridPoint.Right))
            {
              if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[neighbor] = 'F';
              else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[neighbor] = '-';
            }
            else //must be down and left
            {
              discoveredTraces[neighbor] = '7';
            }
          }
        }
      }
      
      foreach (var d in discoveredTraces)
      {
        mainboard[d.Key] = d.Value;
      }
    } while (discoveredTraces.Count != 0);

    return $"total mainboard traces: {mainboard.Count}";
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