namespace FizzBuzz;

/// <summary>
/// Result of a FizzBuzz replacement run.
/// </summary>
/// <param name="Output">The input text with words replaced.</param>
/// <param name="Count">Number of replaced words (Fizz, Buzz and FizzBuzz each count as 1).</param>
public sealed record FizzBuzzResult
(
    string Output, int Count 
);