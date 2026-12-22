namespace AdventOfCode2026.Day9;

using System.Text;
using Util;

public class Day9Problems : Problems
{
  protected override int Day => 9;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    //TODO delete
    return "skip";
    
    if (isTestInput)
    {
      input = TinyTestInput.Split('\n');
    }
    
    var xBound = input[0].Length;
    var yBound = input.Length;

    var mainboard = BuildKnownMainboard(input);

    if (isTestInput)
    {
      PrintBoard(mainboard, xBound, yBound);
    }

    var printTime = 0L;
    foreach (var tile in mainboard)
    {
      var tileTime = CalculatePrintTime(tile.Key, tile.Value);
      printTime += tileTime;
    }
    
    return printTime.ToString();
  }

  private static Dictionary<GridPoint, char> BuildKnownMainboard(string[] input, bool followCycles = false)
  {
    var xBound = input[0].Length;
    var yBound = input.Length;
    var totalOpenTraces = 0;
    var mainboard = new Dictionary<GridPoint, char>();

    for (var y = 0; y < yBound; y++)
    {
      for (var x = 0; x < xBound; x++)
      {
        if(input[y][x] != '.' ||
           x == 0 && y == 0 || //initialize every corner so we also search them
           x == xBound - 1 && y == 0 ||
           x == 0 && y == yBound - 1 ||
           x == xBound - 1 && y == yBound - 1) 
            mainboard[new(x, y)] = input[y][x];

        if (input[y][x] != '#') totalOpenTraces++;
      }
    }

    var includeCorners = true;
    var discoveredTraces = new Dictionary<GridPoint, char>();
    do
    {
      discoveredTraces.Clear();
      
      foreach (var point in GetAllOpenPointsWithNeighboringTraces(mainboard, xBound, yBound, includeCorners))
      {
        var knownConnections = new HashSet<GridPoint>();
        var potentialConnections = new HashSet<GridPoint>();
        foreach (var neighbor in point.GetCardinalNeighbors(xBound, yBound))
        {
          var neighborDirection = neighbor - point; 
          if (mainboard.TryGetValue(neighbor, out var neighboringTrace) && neighboringTrace != '.')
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
        }

        if (knownConnections.Count == 2)
        {
          if (knownConnections.Contains(GridPoint.Up))
          {
            if (knownConnections.Contains(GridPoint.Right)) discoveredTraces[point] = 'L';
            else if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = '|';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = 'J';
          }
          else if (knownConnections.Contains(GridPoint.Right))
          {
            if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = 'F';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = '-';
          }
          else //must be down and left
          {
            discoveredTraces[point] = '7';
          }
        }
        else if (knownConnections.Count + potentialConnections.Count == 2)
        {
          knownConnections.UnionWith(potentialConnections);
            
          if (knownConnections.Contains(GridPoint.Up))
          {
            if (knownConnections.Contains(GridPoint.Right)) discoveredTraces[point] = 'L';
            else if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = '|';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = 'J';
          }
          else if (knownConnections.Contains(GridPoint.Right))
          {
            if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = 'F';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = '-';
          }
          else //must be down and left
          {
            discoveredTraces[point] = '7';
          }
        }
        else if (followCycles && knownConnections.Count > 0 && knownConnections.Count + potentialConnections.Count > 2)
        {
          if (knownConnections.Count > 1) 
            throw new ThisShouldNeverHappenException($"too many connections known: {knownConnections.Count}");
          
          var validPotentialConnections = new HashSet<GridPoint>();
          var baseConnection = knownConnections.First() + point;

          foreach (var connection in 
                   potentialConnections.Where(connection => 
                     !TryEliminateCycle([baseConnection, point], connection + point, totalOpenTraces, 
                       xBound, yBound, ref mainboard)))
          {
            validPotentialConnections.Add(connection);
          }

          if (validPotentialConnections.Count != 1) continue;
          
          
          knownConnections.Add(validPotentialConnections.First());
            
          if (knownConnections.Contains(GridPoint.Up))
          {
            if (knownConnections.Contains(GridPoint.Right)) discoveredTraces[point] = 'L';
            else if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = '|';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = 'J';
          }
          else if (knownConnections.Contains(GridPoint.Right))
          {
            if (knownConnections.Contains(GridPoint.Down)) discoveredTraces[point] = 'F';
            else if (knownConnections.Contains(GridPoint.Left)) discoveredTraces[point] = '-';
          }
          else //must be down and left
          {
            discoveredTraces[point] = '7';
          }
        }
      }
      
      foreach (var d in discoveredTraces)
      {
        mainboard[d.Key] = d.Value;
      }

      includeCorners = false;
    } while (discoveredTraces.Count != 0);

    return mainboard;
  }

  private static bool TryEliminateCycle(HashSet<GridPoint> currentCycle, GridPoint currentPoint, 
    int totalOpenTraces, int xBound, int yBound, ref Dictionary<GridPoint, char> mainboard)
  {
    //if current cycle size is totalOpenTraces, return false
    if (currentCycle.Count == totalOpenTraces - 1) return false;
    
    //look for known/potential connections to current point that aren't in current cycle
    var knownConnections = new HashSet<GridPoint>();
    var potentialConnections = new HashSet<GridPoint>();
    
    foreach (var neighbor in currentPoint.GetCardinalNeighbors(xBound, yBound))
    {
      if(currentCycle.Contains(neighbor)) continue;
      
      var neighborDirection = neighbor - currentPoint; 
      if (mainboard.TryGetValue(neighbor, out var neighboringTrace) && neighboringTrace != '.')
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
    }
    
    //if 0, return true (cycle too small or invalid)
    if (knownConnections.Count == 0 && potentialConnections.Count == 0) return true;

    //if 1, recurse
    if (knownConnections.Count == 1)
    {
      var nextCycle = new HashSet<GridPoint>(currentCycle) { currentPoint };
      return TryEliminateCycle(nextCycle, knownConnections.First() + currentPoint, totalOpenTraces, xBound, yBound, ref mainboard);
    }
    
    if (knownConnections.Count == 0 && potentialConnections.Count == 1)
    {      
      var nextCycle = new HashSet<GridPoint>(currentCycle) { currentPoint };
      return TryEliminateCycle(nextCycle, potentialConnections.First() + currentPoint, totalOpenTraces, xBound, yBound, ref mainboard);
    }
    
    //else return false (we can't eliminate this)
    return false;
  }

  private static IEnumerable<GridPoint>
    GetAllOpenPointsWithNeighboringTraces(Dictionary<GridPoint, char> mainboard, int xBound, int yBound, bool includeCorners)
  {
    foreach (var neighbor in mainboard
               .SelectMany(point => point.Key.GetCardinalNeighbors(xBound, yBound)))
    {
      if (!mainboard.TryGetValue(neighbor, out var neighboringTerrain) || neighboringTerrain == '.')
      {
        yield return neighbor;
      }
    }

    if (includeCorners)
    {
      var corners = new List<GridPoint>
      {
        new(0, 0),
        new(0, yBound - 1),
        new(xBound - 1, 0),
        new(xBound - 1, yBound - 1)
      };

      foreach (var corner in corners)
      {
        if (!mainboard.TryGetValue(corner, out var cornerTerrain) || cornerTerrain == '.')
        {
          yield return corner;
        }
      }
    }
  }

  private static void PrintBoard(Dictionary<GridPoint, char> mainboard, int xBound, int yBound)
  {
    var sb = new StringBuilder();
    for (var y = 0; y < yBound; y++)
    {
      for (var x = 0; x < xBound; x++)
      {
        sb.Append(mainboard.GetValueOrDefault(new(x, y), '.'));
      }

      sb.AppendLine();
    }
    Console.WriteLine(sb.ToString());
  }

  private static long CalculatePrintTime(GridPoint traceAddress, char trace)
  {
    var basePrint = trace switch
    {
      '|' => 2,
      '-' => 3,
      'F' => 5,
      '7' => 7,
      'L' => 11,
      'J' => 13,
      _ => 0
    };

    return (1 + traceAddress.Y + (1000 * traceAddress.X)) * basePrint;
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    if (isTestInput)
    {
      input = Part2TestInput.Split('\n');
    }
    
    var xBound = input[0].Length;
    var yBound = input.Length;

    var mainboard = BuildKnownMainboard(input, true);

    if (isTestInput)
    {
      PrintBoard(mainboard, xBound, yBound);
    }

    var printTime = 0L;
    foreach (var tile in mainboard)
    {
      var tileTime = CalculatePrintTime(tile.Key, tile.Value);
      printTime += tileTime;
    }
    
    return printTime.ToString();
  }

  private static char[][] ArrayifyBoard(Dictionary<GridPoint, char> mainboard, int xBound, int yBound)
  {
    var result = new char[yBound][];
    for (var y = 0; y < yBound; y++)
    {
      result[y] = new char[xBound];
      for (var x = 0; x < xBound; x++)
      {
        result[y][x] = mainboard.GetValueOrDefault(new(x, y), '.');
      }
    }

    return result;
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
  
  private string TinyTestInput => """
                                         F-7
                                         |#|
                                         L-J
                                         """;
  
  private string Part2TestInput => """
                                   F-7#F7
                                   L.....
                                   F..JF.
                                   L..7..
                                   F.....
                                   L-J#LJ
                                   """;
}