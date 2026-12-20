using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzSolutionNew
{
    /// <summary>
 /// Replaces every third word with "Fizz", every fifth word with "Buzz" and every word that
 /// is both (every fifteenth) with "FizzBuzz".
 /// </summary>
 /// <remarks>
 /// Words are numbered by their position in the text, starting from 1. The length of the word
 /// and its letter case do not matter. Whitespace between words is ignored when counting but
 /// kept in the output. Tokens with no letters or digits are skipped and not counted.
 /// </remarks>
 
        public class FizzBuzzDetector

    {
        /// <summary>Minimum allowed input length.</summary>
        public const int MinLength = 7;
        public const int MaxLength = 100;

        private const int _fizzStep = 3;
        private const int _buzzStep = 5;
        private const string _fizz = "Fizz";
        private const string _buzz = "Buzz";
        /// <summary>
        /// Replaces the words and counts the replacements.
        /// </summary>
        /// <param name="input">The text to process. Must not be null and must be 7 to 100 characters.</param>
        /// <returns>The new text and the number of Fizz, Buzz and FizzBuzz words.</returns>
        /// <exception cref="ArgumentNullException">The input is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The input length is not between 7 and 100.</exception>
        public FizzBuzzResult GetOverlappings(string input)
        {
            Validate(input);

            var output = new StringBuilder(input.Length + 16);
            int wordNumber = 0;
            int count = 0;
            int position = 0;

            while (position < input.Length)
            {
                if (IsWhitespace(input[position]))
                {
                    output.Append(input[position]);
                    position++;
                    continue;
                }

                int tokenEnd = position;
                while (tokenEnd < input.Length && !IsWhitespace(input[tokenEnd]))
                {
                    tokenEnd++;
                }

                int wordStart = FirstAlphanumeric(input, position, tokenEnd);
                if (wordStart < 0)
                {
                    // Symbols only: not a word, copy as is.
                    output.Append(input, position, tokenEnd - position);
                }
                else
                {
                    int wordEnd = LastAlphanumeric(input, position, tokenEnd) + 1;
                    wordNumber++;
                    string replacement = GetReplacement(wordNumber);

                    output.Append(input, position, wordStart - position);       // leading punctuation
                    if (replacement.Length == 0)
                    {
                        output.Append(input, wordStart, wordEnd - wordStart);     // word unchanged
                    }
                    else
                    {
                        output.Append(replacement);
                        count++;
                    }
                    output.Append(input, wordEnd, tokenEnd - wordEnd);          // trailing punctuation
                }
                position = tokenEnd;
            }

            return new FizzBuzzResult(output.ToString(), count);
        }
        private static void Validate(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input string must not be null.");
            }
            if (input.Length < MinLength || input.Length > MaxLength)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(input),
                    input.Length,
                    $"Input length must be between {MinLength} and {MaxLength}.");
            }
        }
        private static bool IsAlphanumeric(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
        }

        private static bool IsWhitespace(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\f';
        }

        /// <summary>Index of the first alphanumeric char in [from, to), or -1 if none.</summary>
        private static int FirstAlphanumeric(string text, int from, int to)
        {
            for (int i = from; i < to; i++)
            {
                if (IsAlphanumeric(text[i]))
                {
                    return i;
                }
            }
            return -1;
        }

        /// Index of the last alphanumeric char in [from, to), or -1 if none
        private static int LastAlphanumeric(string text, int from, int to)
        {
            for (int i = to - 1; i >= from; i--)
            {
                if (IsAlphanumeric(text[i]))
                {
                    return i;
                }
            }
            return -1;
        }


        // Returns the replacement for the n-th word, or an empty string if it stays unchanged.

        private static string GetReplacement(int wordNumber)
        {
            bool isFizz = wordNumber % _fizzStep == 0;
            bool isBuzz = wordNumber % _buzzStep == 0;
            if (isFizz && isBuzz)
            {
                return _fizz + _buzz;
            }
            if (isFizz)
            {
                return _fizz;
            }
            if (isBuzz)
            {
                return _buzz;
            }
            return string.Empty;
        }
    }
}
