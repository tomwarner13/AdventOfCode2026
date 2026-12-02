namespace Tests.Day2Tests;

using AdventOfCode2026.Day2;
using AdventOfCode2026.Util;

public class Day2Tests
{
  private Day2Problems _problems;
  
  [OneTimeSetUp]
  public void Setup()
  {
    _problems = new();
  }
  
  //roygbv but your first MoveNext() gives the second waypoint
  [Test]
  public void MoveOneWaypoint_MovesCorrectly()
  {
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('o'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('y'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('g'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('b'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('v'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('r'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('o'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('y'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('g'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('b'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('v')); 
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('r'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('o'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('y'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('g'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('b'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('v'));
    Assert.That(_problems.MoveOneWaypoint(), Is.EqualTo('r')); 
  }
}