namespace Tests.Day11Tests;

using AdventOfCode2026.Day11;
using AdventOfCode2026.Util;

public class Day11Tests
{
  private Day11Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }

  [TestCase("acc = acc + -359", 2026L, new[] { 2385L })]
  [TestCase("acc = 3937 - acc", 7000L, new [] { -3063L })]
  [TestCase("acc = acc + 513", 1000L, new [] { 487L })]
  [TestCase("acc = 4769 - acc if acc < 2385", 3000L, new [] { 1769L, 3000L })]
  [TestCase("acc = acc + -1 if acc > 2380", 2380L, new [] { 2380L, 2381L })]
  [TestCase("acc = 2109 - acc if acc < 1055", 1100L, new [] { 1100L, 1009L })]
  [TestCase("acc = acc + -10 if acc < 100", 95L, new long[0])]
  [TestCase("acc = acc + 5 if acc > 6", 2L, new [] { 2L })]
  public void ReverseInstructionParses(string input, long target, long[] expectedResult)
  {
    var parsedInput = new Day11Problems.Instruction(input);
    var reverseInstr = Day11Problems.ParseReverseInstruction(parsedInput);

    var result = reverseInstr(target);
    
    Assert.That(result, Is.EquivalentTo(expectedResult));
  }
  
  [Test]
  public void IsProblemClass()
  {
    Assert.That(_problems, Is.AssignableTo<Problems>());
  }
}