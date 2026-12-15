using System.Text;

namespace FizzBuzz;


/// <summary>
/// Replaces every third word with "Fizz", every fifth with "Buzz",
/// and every word that is both with "FizzBuzz".
/// </summary>
public sealed class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;
    private const int FizzStep = 3;
    private const int BuzzStep = 5;

    private const string Fizz = "Fizz";
    private const string Buzz = "Buzz";
    private const string FizzBuzz = "FizzBuzz";

    /// <summary>
    /// Processes the input and returns the transformed text with the number of replacements.
    /// </summary>
    /// <param name="input">Text to process; must be 7 to 100 characters long.</param>
    /// <returns>The output string and the count of Fizz/Buzz/FizzBuzz replacements.</returns>
    /// <exception cref="ArgumentNullException">Input is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Input length is outside 7..100.</exception>
    /// 
    public FizzBuzzResult GetOverlappings( string input )
    {
        ArgumentNullException.ThrowIfNull( input );

        

        if(input.Length < MinLength || input.Length > MaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof( input ), $"Length must be between {MinLength} and {MaxLength}." );
        }

        var output = new StringBuilder( input.Length );
        int wordNumber = 0;
        int count = 0;
        int position = 0;

        while(position < input.Length)
        {
            if(char.IsWhiteSpace( input[position] ))
            {
                output.Append( input[position] );
                position++;
                continue;
            }

            int tokenEnd = FindTokenEnd( input, position );

            int firstAlnum = FindFirstAlphanumeric( input, position, tokenEnd );

            if(firstAlnum < 0)
            {               
                output.Append( input, position, tokenEnd - position );
            }
            else
            {
                int lastAlnum = FindLastAlphanumeric( input, firstAlnum, tokenEnd );

                wordNumber++;

                string? replacement = GetReplacement( wordNumber );

                output.Append( input, position, firstAlnum - position );

                if(replacement is null)
                {
                    output.Append( input, firstAlnum, lastAlnum - firstAlnum + 1 );
                }
                else
                {
                    output.Append( replacement );
                    count++;
                }

                output.Append( input, lastAlnum + 1, tokenEnd - lastAlnum - 1 );
            }

            position = tokenEnd;
        }

        return new FizzBuzzResult( output.ToString(), count );
    }


    private static string? GetReplacement( int wordNumber )
    {

        bool isFizz = wordNumber % FizzStep == 0;

        bool isBuzz = wordNumber % BuzzStep == 0;

        if(isFizz && isBuzz) return FizzBuzz;

        if(isFizz) return Fizz;

        if(isBuzz) return Buzz;

        return null;
    }


    /// <summary>
    /// Returns the index just after the end of the token that starts at <paramref name="start"/>.
    /// </summary>
    private static int FindTokenEnd( string text, int start )
    {
        int end = start;

        while(end < text.Length && !char.IsWhiteSpace( text[end] ))
        {
            end++;
        }
        return end;
    }


    /// <summary>
    /// Returns the index of the first letter or digit in the range, or -1 if there is none.
    /// </summary>
    private static int FindFirstAlphanumeric( string text, int start, int end )
    {
        for(int i = start; i < end; i++)
        {
            if(char.IsLetterOrDigit( text[i] )) 
                return i;
        }
        return -1;
    }




    /// <summary>
    /// Returns the index of the last letter or digit in the range, or -1 if there is none.
    /// </summary>
    private static int FindLastAlphanumeric( string text, int start, int end )
    {
        for(int i = end - 1; i >= start; i--)
        {
            if(char.IsLetterOrDigit( text[i] )) return i;
        }
        return -1;
    }

 
}