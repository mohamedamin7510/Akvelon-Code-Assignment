
using NUnit.Framework;

namespace FizzBuzz;


[TestFixture]
public class FizzBuzzDetectorTests
{
    private FizzBuzzDetector _detector = null!;

    [SetUp]
    public void SetUp()
    {
        _detector = new FizzBuzzDetector();
    }

    [Test]
    public void GetOverlappings_ExampleFromTask_ReturnsExpectedOutputAndCount()
    {
        const string input =
            "Mary had a little lamb\nLittle lamb, little lamb\n" +
            "Mary had a little lamb\nIt's fleece was white as snow";

        const string expected =
            "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

        var result = _detector.GetOverlappings( input );

        Assert.That( result.Output, Is.EqualTo( expected ) );
        Assert.That( result.Count, Is.EqualTo( 9 ) );
    }



    [Test]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>( () => _detector.GetOverlappings( null! ) );
    }



    [TestCase( "a b c" )]
    [TestCase( "" )]
    public void GetOverlappings_TooShort_ThrowsArgumentOutOfRange( string input )
    {
        Assert.Throws<ArgumentOutOfRangeException>( () => _detector.GetOverlappings( input ) );
    }


    [Test]
    public void GetOverlappings_TooLong_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _detector.GetOverlappings( new string( 'a', 101 ) ) );
    }

    [Test]
    public void GetOverlappings_FifteenWords_ProducesFizzBuzzOnFifteenth()
    {
        var result = _detector.GetOverlappings( "a b c d e f g h i j k l m n o" );

        Assert.That( result.Output, Is.EqualTo( "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz" ) );
        Assert.That( result.Count, Is.EqualTo( 7 ) );
    }

    [Test]
    public void GetOverlappings_FewerThanThreeWords_NothingReplaced()
    {
        var result = _detector.GetOverlappings( "hello world" );

        Assert.That( result.Output, Is.EqualTo( "hello world" ) );
        Assert.That( result.Count, Is.EqualTo( 0 ) );
    }

    [Test]
    public void GetOverlappings_SymbolOnlyTokens_AreSkippedAndNotCounted()
    {       
        var result = _detector.GetOverlappings( "a -- b !! c" );

        Assert.That( result.Output, Is.EqualTo( "a -- b !! Fizz" ) );
        Assert.That( result.Count, Is.EqualTo( 1 ) );
    }

    [Test]
    public void GetOverlappings_PunctuationAroundWord_IsPreserved()
    {
        var result = _detector.GetOverlappings( "one two (three), four" );

        Assert.That( result.Output, Is.EqualTo( "one two (Fizz), four" ) );
    }

    [Test]
    public void GetOverlappings_MultipleSpacesAndNewlines_ArePreserved()
    {
        var result = _detector.GetOverlappings( "a   b\n\nc  d" );

        Assert.That( result.Output, Is.EqualTo( "a   b\n\nFizz  d" ) );
    }

  

}