namespace Tests.Day8Tests;

using AdventOfCode3000.Day8;
using AdventOfCode3000.Util;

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