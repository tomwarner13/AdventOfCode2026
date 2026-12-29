namespace AdventOfCode2026.Day11;

using Util;

public class Day11Problems : Problems
{
  protected override int Day => 11;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var accumulator = 
      input.Aggregate(2026L, (current, instruction) 
        => ParseInstruction(instruction)(current));
    
    return accumulator.ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    Array.Reverse(input);

    IEnumerable<Range> currentRanges = new List<Range> { new(2026L, 2026L) };

    foreach (var instruction in input)
    {
      var nextRanges = new List<Range>();

      var reversedOp = RangeParseReversedInstruction(instruction);
      foreach (var range in currentRanges)
      {
        nextRanges.AddRange(reversedOp(range));
      }

      currentRanges = Range.MergeRanges([.. nextRanges]);
    }

    return currentRanges.Sum(range => range.Size).ToString();
  }
  
  private static Func<long, long> ParseInstruction(string instruction)
  {
    var sides = instruction.Split(" if ");
    Func<long, bool> testAcc;
    
    if (sides.Length == 1)
    {
      testAcc = _ => true;
    }
    else
    {
      var conditional = sides[1];
      var comparer = StringUtils.ExtractLongsFromString(conditional, true).First();
      if (conditional.Contains('<'))
      {
        testAcc = i => i < comparer;
      }
      else
      {
        testAcc = i => i > comparer;
      }
    }

    var operation = sides[0];
    var adjustment = StringUtils.ExtractLongsFromString(operation, true).First();
    Func<long, long> operate;
    if (operation.Contains('+'))
    {
      operate = i => i + adjustment;
    }
    else
    {
      operate = i => adjustment - i;
    }

    return i => testAcc(i) ? operate(i) : i;
  }

  private static Func<Range, Range[]> RangeParseReversedInstruction(string instruction)
  {
    if (!instruction.Contains(" if "))
    {
      return r => 
        [new(ParseReverseInstruction(instruction)(r.Min).First(), ParseReverseInstruction(instruction)(r.Max).First())];
    }
    
    var sides = instruction.Split(" if ");
    var rawOp = sides[0];
    var rawCond = sides[1];

    var constant = StringUtils.ExtractLongsFromString(rawOp, true).First();
    var test = StringUtils.ExtractLongsFromString(rawCond, true).First();
    var isGt = rawCond.Contains('>');

    if (rawOp.Contains('+'))
    {
      return range =>
      {
        long[] splits = isGt ? [test, constant + test] : [test - 1, constant + test - 1];
        
        var splitRanges = Range.SplitRange(range, splits);
        var result = new List<Range>();

        foreach (var split in splitRanges)
        {
          var mins = ParseReverseInstruction(instruction)(split.Min);
          var maxen = ParseReverseInstruction(instruction)(split.Max);

          var i = 0;
          foreach (var min in mins)
          {
            result.Add(new(min, maxen[i]));
            i++;
          }
        }

        return [.. Range.MergeRanges(result)];
      };
    }

    return range =>
    {
      long[] splits = isGt ? [constant - test - 1, test] : [constant - test, test - 1];
      
      var splitRanges = Range.SplitRange(range, splits);
      var result = new List<Range>();

      foreach (var split in splitRanges)
      {
        //this may not work if something gets reversed?
        var mins = ParseReverseInstruction(instruction)(split.Min);
        var maxen = ParseReverseInstruction(instruction)(split.Max);

        var i = 0;
        foreach (var min in mins)
        {
          result.Add(new(min, maxen[i]));
          i++;
        }
      }

      return [.. Range.MergeRanges(result)];
    };
  }

  public static Func<long, long[]> ParseReverseInstruction(string instruction)
  {
    var sides = instruction.Split(" if ");
    var operation = sides[0];
    var adjustment = StringUtils.ExtractLongsFromString(operation, true).First();
    
    Func<long, long> operate;
    if (operation.Contains('+'))
    {
      operate = i => i - adjustment;
    }
    else
    {
      operate = i => adjustment - i;
    }

    if (sides.Length == 1)
    {
      return i => [operate(i)];
    }
    
    var rawConditional = sides[1];
    var comparer = StringUtils.ExtractLongsFromString(rawConditional, true).First();
    Func<long, bool> conditional;
    if (rawConditional.Contains('<'))
    {
      conditional = i => i < comparer;
    }
    else
    {
      conditional = i => i > comparer;
    }

    return i =>
    {
      var results = new List<long>();

      //if target is out of the if range, return target
      if (!conditional(i))
        results.Add(i);

      //evaluate the operation anyway; if it leads to a target inside the if range, also return that one
      var adjustedTarget = operate(i);
      if(conditional(adjustedTarget))
        results.Add(adjustedTarget);
      
      return [.. results];
    };
  }
  
  protected override string TestInput => """
                                         acc = acc + 48 if acc < 460
                                         acc = 1538 - acc
                                         acc = 2109 - acc if acc > 1055
                                         acc = acc + 513
                                         acc = acc + -8 if acc > 1554
                                         acc = 3937 - acc
                                         acc = 4773 - acc if acc > 2385
                                         acc = acc + 1 if acc > 2380
                                         acc = 4765 - acc if acc < 2382
                                         acc = acc + -1 if acc < 2384
                                         acc = 4769 - acc if acc < 2385
                                         acc = acc + -359
                                         """;
}