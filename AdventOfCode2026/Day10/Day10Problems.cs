using System.Net;

namespace AdventOfCode2026.Day10;

using Util;

public class Day10Problems : Problems
{
  protected override int Day => 10;

  public override string Problem1(string[] input, bool isTestInput)
  {
    var map = new List<string>();
    var startingRobots = new List<GridPoint>();
    var result = 1L;
    var yPosition = 0;
    
    foreach (var line in input)
    {
      if (!string.IsNullOrWhiteSpace(line))
      {
        for(var x = 0; x < line.Length; x++)
          if(line[x] == '@') startingRobots.Add(new(x, yPosition));
        
        map.Add(line);
        yPosition++;
      }
      else
      {
        result *= CalculateAllRobotMoves([.. map], startingRobots);
        map.Clear();
        startingRobots.Clear();
        yPosition = 0;
      }
    }
    
    //handle that the last line may not be empty
    result *= CalculateAllRobotMoves([.. map], startingRobots);

    return result.ToString();
  }

  private static int CalculateAllRobotMoves(string[] map, List<GridPoint> startingRobots)
  {
    var totalMoves = 0;

    foreach (var robot in startingRobots)
    {
      var pointsByDistance = new Dictionary<GridPoint, int> 
      { 
        { new(robot.X, robot.Y), 0 }
      };

      var currentVisitingPoints = robot.GetCardinalNeighbors()
        .Where(n => !pointsByDistance.ContainsKey(n) && map[n.Y][n.X] != '#')
        .ToList();
      var currentDistance = 1;
      var shelterFound = false;
      
      while (!shelterFound && currentVisitingPoints.Count > 0)
      {
        var nextPointsToVisit = new List<GridPoint>();

        foreach (var point in currentVisitingPoints)
        {
          if (map[point.Y][point.X] == 'S')
          {
            totalMoves += currentDistance;
            shelterFound = true;
            break;
          }

          pointsByDistance[point] = currentDistance;
          nextPointsToVisit.AddRange(point.GetCardinalNeighbors()
            .Where(n => !pointsByDistance.ContainsKey(n) && map[n.Y][n.X] != '#'));
        }

        currentVisitingPoints = nextPointsToVisit;
        currentDistance++;
      }

      if(!shelterFound) throw new ThisShouldNeverHappenException("no route found");
    }

    return totalMoves;
  }

  public override string Problem2(string[] input, bool isTestInput)
  {    
    var map = new List<string>();
    var startingRobots = new List<GridPoint>();
    var shelters = new List<GridPoint>();
    var result = 1L;
    var yPosition = 0;
    
    foreach (var line in input)
    {
      if (!string.IsNullOrWhiteSpace(line))
      {
        for (var x = 0; x < line.Length; x++)
        {
          switch (line[x])
          {
            case '@':
              startingRobots.Add(new(x, yPosition));
              break;
            case 'S':
              shelters.Add(new(x, yPosition));
              break;
          }
        }

        map.Add(line);
        yPosition++;
      }
      else
      {
        var regionResult = CalculateBroadcastRobotMoves([.. map], startingRobots, shelters);
        
        D($"result found: {regionResult}", force: true);
        result *= regionResult;
        
        map.Clear();
        startingRobots.Clear();
        shelters.Clear();
        yPosition = 0;
      }
    }
    
    //handle that the last line may not be empty
    var finalRegionResult = CalculateBroadcastRobotMoves([.. map], startingRobots, shelters);
        
    D($"final region result found: {finalRegionResult}", force: true);
    result *= finalRegionResult;
    
    return result.ToString();
  }
  
  //taking dijkstra's algorithm..........to the Nth dimension
  private int CalculateBroadcastRobotMoves(string[] map, List<GridPoint> startingRobots, List<GridPoint> shelters)
  {
    var maxQueueLength = 0;
    var shelterKey = FlattenPositions(shelters);
    var statesByDistance = new Dictionary<string, int>
    {
      { FlattenPositions(startingRobots), 0 }
    };
    var currentStatesToVisit = 
      GetNextStates(new (startingRobots, 0), statesByDistance, map);
    var shelterDistances = CalculateShelterDistances(map, shelters);

    var currentStateQueue = new PriorityQueue<BroadcastMoveState, int>();
    foreach (var state in currentStatesToVisit)
    {
      currentStateQueue.Enqueue(state, GetStateScore(state, shelterDistances));
    }

    while (currentStateQueue.Count > 0)
    {
      if (currentStateQueue.Count > maxQueueLength + 10)
      {
        D($"New queue max encountered {maxQueueLength}");
        maxQueueLength = currentStateQueue.Count;
      }
      
      var stateToVisit = currentStateQueue.Dequeue();
      if (stateToVisit.Key == shelterKey) return stateToVisit.Cost;
      //skip states which may have been duplicated into the queue at higher cost
      if(statesByDistance.ContainsKey(stateToVisit.Key)) continue;

      statesByDistance[stateToVisit.Key] = stateToVisit.Cost;
      foreach (var nextState in GetNextStates(stateToVisit, statesByDistance, map))
      {
        currentStateQueue.Enqueue(nextState, GetStateScore(nextState, shelterDistances));
      }
    }

    throw new ThisShouldNeverHappenException("no valid sequence found");
  }

  private static Dictionary<GridPoint, int> CalculateShelterDistances(string[] map, List<GridPoint> shelters)
  {
    var result = shelters.ToDictionary(s => s, _ => 0);
    var distanceFromShelter = 1;
    var pointsToVisit = shelters.SelectMany(s => s.GetCardinalNeighbors()
      .Where(n => map[n.Y][n.X] != '#'))
      .ToList();

    while (pointsToVisit.Count > 0)
    {
      HashSet<GridPoint> nextPointsToVisit = [];
      foreach (var point in pointsToVisit)
      {
        result.TryAdd(point, distanceFromShelter);
        foreach (var neighbor in point.GetCardinalNeighbors()
                   .Where(n => map[n.Y][n.X] != '#' && !result.ContainsKey(n)))
        {
          nextPointsToVisit.Add(neighbor);
        }
      }

      distanceFromShelter++;
      pointsToVisit = [.. nextPointsToVisit];
    }
    
    return result;
  }
  
  private static IEnumerable<BroadcastMoveState> GetNextStates(BroadcastMoveState currentRobots,
    Dictionary<string, int> visitedStates, string[] map)
  {
    foreach (var possibleMove in GridPoint.CardinalDirections)
    {
      var possibleNextState = 
        (from robot in currentRobots.Positions 
          let movedRobot = robot + possibleMove 
          select map[movedRobot.Y][movedRobot.X] != '#' ? movedRobot : robot)
        .ToList();

      if (!visitedStates.ContainsKey(FlattenPositions(possibleNextState))) 
        yield return new(possibleNextState, currentRobots.Cost + 1);
    }
  }

  private static int GetStateScore(BroadcastMoveState state, Dictionary<GridPoint, int> shelterCosts)
    => state.Positions.Select(p => shelterCosts[p]).Max() + state.Cost;

  private static string FlattenPositions(List<GridPoint> points)
    => string.Join('|', points.Select(p => p.ToString()));
  
  protected override string TestInput => """
                                         ###################
                                         #@#...#@....#@....#
                                         #.#.#.#.###.#.#####
                                         #...#.#.#.#.#.#...#
                                         #.#####.#.#.#.#.#.#
                                         #....S#...#S#...#S#
                                         ###################

                                         #########################
                                         #@..#.#@....#@..#.#@....#
                                         #.###.#.#####.#.#.#####.#
                                         #.....#.#...#.#.#.#.#...#
                                         #####.#.#.###.###.#.#.###
                                         #....S#....S#....S#....S#
                                         #########################

                                         #########################
                                         #@..#...#@....#.#@......#
                                         #.#.#.#.#.#####.#.#.#####
                                         #.#...#.#.#.....#.#.....#
                                         #.#######.#.###.#.#####.#
                                         #...#...#.#...#.#.#...#.#
                                         #.#.#.###.###.#.#.###.#.#
                                         #.#....S#.....#S#...#..S#
                                         #########################
                                         """;

  private struct BroadcastMoveState(List<GridPoint> positions, int cost)
  {
    public readonly string Key = FlattenPositions(positions);
    public readonly IReadOnlyList<GridPoint> Positions = positions;
    public readonly int Cost = cost;
  }
}