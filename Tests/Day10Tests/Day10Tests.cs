namespace Tests.Day10Tests;

using AdventOfCode2026.Day10;
using AdventOfCode2026.Util;

public class Day10Tests
{
  private Day10Problems _problems;
  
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