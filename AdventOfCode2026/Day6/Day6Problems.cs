namespace AdventOfCode2026.Day6;

using Util;

public class Day6Problems : Problems
{
  protected override int Day => 6;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var idsByConnections = new Dictionary<int, HashSet<int>>();

    foreach (var line in input)
    {
      var lineIds = StringUtils.ExtractIntsFromString(line).ToArray();
      if (!idsByConnections.TryAdd(lineIds[0], [.. lineIds[1..]]))
      {
        idsByConnections[lineIds[0]].UnionWith(lineIds[1..]);
      }

      foreach (var light in lineIds[1..])
      {
        if (!idsByConnections.TryAdd(light, [lineIds[0]]))
          idsByConnections[light].Add(lineIds[0]);
      }
    }
    
    var currentLight = idsByConnections.OrderBy(kvp => kvp.Value.Count).First();
    
    var orderedLights = new List<int>();
    var visitedLights = new HashSet<int>();
    var endOfRowMarker = 2;

    while (orderedLights.Count < idsByConnections.Count)
    {
      orderedLights.Add(currentLight.Key);
      visitedLights.Add(currentLight.Key);

      var connectedLights = currentLight.Value.Where(l => !visitedLights.Contains(l)).ToArray();

      if (connectedLights.Length == 1) endOfRowMarker = 0;
      var bestConnection = -1;

      if (endOfRowMarker == 2)
      {
        var leastConnections = 5;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count(l => !visitedLights.Contains(l));
          if (activeConnections >= leastConnections) continue;
          leastConnections = activeConnections;
          bestConnection = light;
        }
      }
      else
      {
        var mostConnections = -1;
        foreach (var light in connectedLights)
        {
          var activeConnections = idsByConnections[light].Count;
          if (activeConnections <= mostConnections) continue;
          mostConnections = activeConnections;
          bestConnection = light;
        }
        
        endOfRowMarker++;
      }

      if(bestConnection > -1) currentLight = new(bestConnection, idsByConnections[bestConnection]);
    }

    return orderedLights[orderedLights.Count / 2].ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
  }

  //more useful troubleshooting input, 5x5 in ascending order
  protected override string TestInput => """
                                         1-2,6
                                         2-7,3
                                         3-8,4
                                         4-9,5
                                         5-10
                                         6-11,7
                                         7-8,12
                                         8-9,13
                                         9-14,10
                                         10-15
                                         11-16,12
                                         12-17,13
                                         13-18,14
                                         14-19,15
                                         15-20
                                         16-17,21
                                         17-18,22
                                         18-19,23
                                         19-24,20
                                         20-25
                                         21-22
                                         22-23
                                         23-24
                                         24-25
                                         """;

  // protected override string TestInput => """
  //                                        7-8
  //                                        6-9,8
  //                                        1-4,6
  //                                        5-7,6,2
  //                                        9-2,4
  //                                        3-1
  //                                        8-3
  //                                        """;
}