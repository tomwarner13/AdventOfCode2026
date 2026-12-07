namespace Tests.Day7Tests;

using AdventOfCode2026.Day7;
using AdventOfCode2026.Util;
using Microsoft.Z3;

public class Day7Tests
{
  private Day7Problems _problems;
  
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

  [Test]
  public void Z3Sandbox()
  {
    using var ctx = new Context();
    var solver = ctx.MkSolver();
    //(1,2) -> (9,4) should have midpoint (5,3)
    var p1x = ctx.MkIntConst("p1:x");
    var p1y = ctx.MkIntConst("p1:y");
    solver.Add(ctx.MkEq(p1x, ctx.MkInt(1)));
    solver.Add(ctx.MkEq(p1y, ctx.MkInt(2)));
    
    var p2x = ctx.MkIntConst("p2:x");
    var p2y = ctx.MkIntConst("p2:y");
    solver.Add(ctx.MkEq(p2x, ctx.MkInt(9)));
    solver.Add(ctx.MkEq(p2y, ctx.MkInt(4)));
    
    var pMx = ctx.MkIntConst("pM:x");
    var pMy = ctx.MkIntConst("pM:y");
    //pMx = (p1x + p2x) / 2
    solver.Add(ctx.MkEq(pMx, ctx.MkDiv(ctx.MkAdd(p1x, p2x), ctx.MkInt(2))));
    //pMy = (p1y + p2y) / 2
    solver.Add(ctx.MkEq(pMy, ctx.MkDiv(ctx.MkAdd(p1y, p2y), ctx.MkInt(2))));
    
    Assert.AreEqual(solver.Check(), Status.SATISFIABLE);
    
    Assert.AreEqual(((IntNum)solver.Model.Evaluate(pMx)).Int, 5);
    Assert.AreEqual(((IntNum)solver.Model.Evaluate(pMy)).Int, 3);
  }
}