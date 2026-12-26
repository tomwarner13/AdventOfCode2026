namespace AdventOfCode2026.Day11;

using Util;

public class Day11Problems : Problems
{
  protected override int Day => 11;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    // var accumulator = 
    //   input.Aggregate(2026, (current, instruction) 
    //     => ParseInstruction(instruction)(current));

    var accumulator = 2026L;

    foreach (var instr in input)
    {
      accumulator = ParseInstruction(instr)(accumulator);
      D(instr);
      D(accumulator);
    }
    
    return accumulator.ToString();
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    throw new NotImplementedException();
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