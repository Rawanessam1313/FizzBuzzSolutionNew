using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzSolutionNew   // Immutable result of a  FizzBuzzDetector 
{  
    public class FizzBuzzResult
    {
        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }

       
        public string OutputString { get; }  //The text with replaced words 

     
        public int Count { get; }    // The number of Fizz, Buzz and FizzBuzz words in the output
    }
}

