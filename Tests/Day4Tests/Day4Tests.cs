namespace Tests.Day4Tests;

using AdventOfCode3000.Day4;

public class Day4Tests
{
  private Day4Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }

  [Test]
  public void ThrowsNotImplementedException()
  {
    Assert.Throws<NotImplementedException>(() => _problems.Problem1([], true));
  }
}