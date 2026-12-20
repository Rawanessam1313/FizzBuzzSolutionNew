
using System;
using FizzBuzzSolutionNew;
using Xunit;

namespace FizzBuzz.Test
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void GetOverlappings_TaskExample_ReturnsExpectedOutputAndCount()
        {
            string input = "Mary had a little lamb\n" +
                           "Little lamb, little lamb\n" +
                           "Mary had a little lamb\n" +
                           "It's fleece was white as snow";

            string expected = "Mary had Fizz little Buzz\n" +
                              "Fizz lamb, little Fizz\n" +
                              "Buzz had Fizz little lamb\n" +
                              "FizzBuzz fleece was Fizz as Buzz";

            FizzBuzzResult result = _detector.GetOverlappings(input);

            Assert.Equal(expected, result.OutputString);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void GetOverlappings_NullInput_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => _detector.GetOverlappings(null!));
        }

        [Fact]
        public void GetOverlappings_TooShortInput_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _detector.GetOverlappings("a b c"));
        }

        [Fact]
        public void GetOverlappings_TooLongInput_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _detector.GetOverlappings(new string('a', 101)));
        }

        [Fact]
        public void GetOverlappings_FifteenWords_ProducesFizzBuzzOnFifteenth()
        {
            FizzBuzzResult result = _detector.GetOverlappings(
                "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15");

            Assert.Equal(
                "1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz",
                result.OutputString);

            Assert.Equal(7, result.Count);
        }
    }
}
