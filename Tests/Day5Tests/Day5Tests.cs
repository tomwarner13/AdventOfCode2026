namespace Tests.Day5Tests;

using AdventOfCode2026.Day5;
using AdventOfCode2026.Util;

public class Day5Tests
{
  private Day5Problems _problems;
  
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