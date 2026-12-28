namespace AdventOfCode2026.Util;

public readonly struct Range : IEquatable<Range>
{
  public readonly long Min;
  public readonly long Max;

  public Range(long n1, long n2)
  {
    if (n1 < n2)
    {
      Min = n1;
      Max = n2;
    }
    else
    {
      Max = n1;
      Min = n2;
    }
  }

  public long Size => Max - Min + 1;

  public override string ToString() => $"{Min} -> {Max}";

  public bool Equals(Range other) => Min == other.Min && Max == other.Max;

  public override bool Equals(object? obj) => obj is Range other && Equals(other);
  
  public override int GetHashCode() => HashCode.Combine(Min, Max);

  public static bool operator ==(Range a, Range b) => a.Equals(b);
  
  public static bool operator !=(Range a, Range b) => !a.Equals(b);

  public static IEnumerable<Range> MergeRanges(List<Range> ranges)
  {
    if (ranges.Count == 0) yield break;
    
    var sorted = ranges.OrderBy(r => r.Min).ToArray();

    var curMin = sorted[0].Min;
    var curMax = sorted[0].Max;

    foreach (var range in sorted[1..])
    {
      if (range.Min > curMax + 1)
      {
        yield return new(curMin, curMax);
        curMin = range.Min;
        curMax = range.Max;
      }
      else
      {
        curMax = Math.Max(curMax, range.Max);
      }
    }
    
    yield return new(curMin, curMax);
  }

  /// <summary>
  /// Converts a single range into N ranges, splitting on every point in the arguments
  /// </summary>
  /// <param name="range">Range to split</param>
  /// <param name="splits">For every M in [splits] within the range, will break into [lower, M] and [M+1, upper]</param>
  /// <returns></returns>
  public static IEnumerable<Range> SplitRange(Range range, IEnumerable<long> splits)
  {
    var splitsToApply = splits.Where(s => range.Min <= s && range.Max > s).Order();

    var position = range.Min;
    foreach (var split in splitsToApply)
    {
      yield return new(position, split);
      position = split + 1;
    }

    yield return new(position, range.Max);
  }
}