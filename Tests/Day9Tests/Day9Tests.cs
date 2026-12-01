namespace Tests.Day9Tests;

using AdventOfCode2026.Day9;
using AdventOfCode2026.Util;

public class Day9Tests
{
  private Day9Problems _problems;
  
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