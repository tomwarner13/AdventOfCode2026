namespace AdventOfCode2026.Day1;

using Util;

public class Day1Problems : Problems
{
  protected override int Day => 1;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var idsByCount = new Dictionary<int, int>();
    foreach (var id in input.Select(int.Parse))
    {
      if (!idsByCount.TryAdd(id, 1)) idsByCount[id]++;
    }

    var topThreeIds = idsByCount.OrderByDescending(id => id.Value).Take(3)
      .Select(id => id.Key).ToArray();

    return (topThreeIds[0] * topThreeIds[1] * topThreeIds[2]).ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {    
    var idsByCount = new Dictionary<int, int>();
    foreach (var id in input.Select(int.Parse))
    {
      if (!idsByCount.TryAdd(id, 1)) idsByCount[id]++;
    }

    var bottomThreeIds = idsByCount.OrderBy(id => id.Value).Take(3)
      .Select(id => id.Key).ToArray();

    return (bottomThreeIds[0] * bottomThreeIds[1] * bottomThreeIds[2]).ToString();
  }
  
  protected override string TestInput => @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";
}