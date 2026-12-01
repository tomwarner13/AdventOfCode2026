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

  [Test]
  public void IsProblemClass()
  {
    Assert.That(_problems, Is.AssignableTo<Problems>());
  }
}