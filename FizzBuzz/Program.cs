
using FizzBuzz;

string Input = "Mary had a little lamb" +
    " Little lamb," +
    " little lamb Mary had a little lamb" +
    " It's fleece was white as snow";

var fizzBuzzDetector = new FizzBuzzDetector();

FizzBuzzResult result = null;
try
{
    result = fizzBuzzDetector.GetOverlappings( Input );
    Console.WriteLine( result.Output );
    Console.WriteLine( result.Count );
}
catch(Exception e)
{
    Console.WriteLine(e.Message);
}



