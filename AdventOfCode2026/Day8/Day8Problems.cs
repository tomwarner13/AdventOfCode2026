namespace AdventOfCode2026.Day8;

using System.Text;
using Util;

public class Day8Problems : Problems
{
  protected override int Day => 8;
  
  public override string Problem1(string[] input, bool isTestInput)
  {
    var seed = StringUtils.ExtractWordsFromString(input[0]).Last();
    var passwordStart = StringUtils.ExtractIntsFromString(input[1]).First();
    var passwordLength = StringUtils.ExtractIntsFromString(input[2]).First();

    var generatedString = seed;
    var step = 0;
    while (generatedString.Length < passwordStart + passwordLength)
    {
      var append = generatedString[step .. ((2 * step) + 1)].ToCharArray();
      Array.Reverse(append);
      generatedString += new string(append);
      step++;
    }

    return generatedString[(passwordStart - 1) .. (passwordStart + passwordLength - 1)];
  }

  public override string Problem2(string[] input, bool isTestInput)
  {
    var seed = StringUtils.ExtractWordsFromString(input[0]).Last();
    var passwordStart = StringUtils.ExtractLongsFromString(input[1]).First() + 100000000000000;
    var passwordLength = StringUtils.ExtractIntsFromString(input[2]).First();

    var finalPassword = new StringBuilder();
    for (var pos = passwordStart; pos < passwordStart + passwordLength; pos++)
    {
      finalPassword.Append(GetReferencedPassPasswordCharRecursive(seed, pos - 1));
    }

    return finalPassword.ToString();
  }

  //this is a zero-indexed position, problem uses 1-indexed
  private static char GetReferencedPassPasswordCharRecursive(string seed, long position) 
  {
    if (position < seed.Length) return seed[(int)position];

    var baseIndex = position - seed.Length;
    var sigmaPosition = ((long)Math.Sqrt(1 + (8 * baseIndex)) - 1) / 2; //where are we in the ascending sum sequence?
    var lengthOfActiveSequence = sigmaPosition + 1;
    var baseOfActiveSequence = (sigmaPosition * lengthOfActiveSequence) / 2;
    var positionInSequence = baseOfActiveSequence + lengthOfActiveSequence - baseIndex - 1;
    var startOfReferenceSequence = lengthOfActiveSequence - 1;
    var referencedPosition = startOfReferenceSequence + positionInSequence;
    return GetReferencedPassPasswordCharRecursive(seed, referencedPosition);
  }
  
  protected override string TestInput => """
                                         Seed: abcde
                                         Password start: 60
                                         Password length: 8
                                         """;
}