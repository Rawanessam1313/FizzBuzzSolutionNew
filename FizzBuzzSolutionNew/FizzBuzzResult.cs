using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzSolutionNew
{
    public class FizzBuzzResult
    {
        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }

        ///The text with replaced words 
        public string OutputString { get; }

        /// The number of Fizz, Buzz and FizzBuzz words in the output
        public int Count { get; }
    }
}

