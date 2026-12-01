namespace Tests.Day8Tests;

using AdventOfCode2026.Day8;
using AdventOfCode2026.Util;

public class Day8Tests
{
  private Day8Problems _problems;
  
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