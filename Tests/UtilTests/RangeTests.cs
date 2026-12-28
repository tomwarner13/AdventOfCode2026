namespace Tests.UtilTests;

using AdventOfCode2026.Util;

public class RangeTests
{
  [TestCase(new [] { 0L, 100L }, new [] { 0L, 100L })]
  [TestCase(new [] { 0L, 100L, 10L, 30L, 8L, 95L }, new [] { 0L, 100L })]
  [TestCase(new [] { 0L, 50L, 51L, 100L }, new [] { 0L, 100L })]
  [TestCase(new [] { 0L, 10L, 90L, 100L }, new [] { 0L, 10L, 90L, 100L })]
  [TestCase(new [] { 0L, 100L, 10L, 90L }, new [] { 0L, 100L })]
  [TestCase(new [] { -30L, 50L, 17L, 100L }, new [] { -30L, 100L })]
  public void MergeRangesTests(long[] inputs, long[] outputs)
  {
    var constructedInputs = new Range[inputs.Length / 2];
    var constructedOutputs = new Range[outputs.Length / 2];

    for (var i = 0; i < inputs.Length; i += 2)
      constructedInputs[i / 2] = new(inputs[i], inputs[i + 1]);
    
    for (var i = 0; i < outputs.Length; i += 2)
      constructedOutputs[i / 2] = new(outputs[i], outputs[i + 1]);
    
    var result = Range.MergeRanges([.. constructedInputs]).ToArray();
    
    Assert.That(result, Is.EquivalentTo(constructedOutputs));
  }

  [TestCase(0L, 100L, new long[0], new [] { 0L, 100L })]
  [TestCase(0L, 100L, new [] { 100L, 700L }, new [] { 0L, 100L })]
  [TestCase(0L, 100L, new [] { 10L, 70L }, new [] { 0L, 10L, 11L, 70L, 71L, 100L })]
  [TestCase(0L, 100L, new [] { 0L, 10L, 5L }, new [] { 0L, 0L, 1L, 5L, 6L, 10L, 11L, 100L })]
  [TestCase(0L, 10L, new [] { 10L }, new [] { 0L, 10L })]
  [TestCase(0L, 10L, new [] { 9L }, new [] { 0L, 9L, 10L, 10L })]
  public void SplitRangesTests(long min, long max, long[] splits, long[] outputs)
  {
    var constructedOutputs = new Range[outputs.Length / 2];

    for (var i = 0; i < outputs.Length; i += 2)
      constructedOutputs[i / 2] = new(outputs[i], outputs[i + 1]);
    
    var result = Range.SplitRange(new (min, max), splits).ToArray();
    
    Assert.That(result, Is.EquivalentTo(constructedOutputs));
  }
}