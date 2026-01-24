using FizzBuzz1NS;
using System.Text;
using System.Text.RegularExpressions;

namespace FizzBuzz2NS
{
    /// <summary>
    /// This class extends FizzBuzz1 by adding another substitution to the output range and by adding a new report method to count occurrences of strings/numbers.
    /// </summary>
    public class FizzBuzz2 : FizzBuzz1
    {
        /// <summary>
        /// A String constant to hold the lucky string we use for the modified output method.
        /// </summary>
        public const string Lucky = "lucky";

        /// <summary>
        /// Prints each number in an inclusive range from StartNumber to EndNumber set by SetRange.
        /// If the current number contains the digit 3, print lucky.
        /// If the current number is a factor of 15, print fizzbuzz.
        /// If the current number is a factor of 5, print buzz.
        /// If the current number is a factor of 3, print fizz.
        /// If the current number is not a factor of 15, 5, or 3, or does not contain "3" print the number as is.
        /// </summary>
        /// <returns>A space separated list of numbers/substituted strings within the inclusive range.</returns>
        public override string GetOutput()
        {
            // Create a new string builder to build our output string
            StringBuilder sb = new StringBuilder();

            // Iterate across the range set by SetRange inclusively
            for (int i = StartNumber; i <= EndNumber; i++)
            {
                if(i.ToString().Contains('3'))
                {
                    // If the current number contains the digit 3 anywhere within, append lucky to the output string using the string constant.
                    sb.Append(Lucky);
                }
                else if (i % 15 == 0)
                {
                    // If the current number is divisible by 15, append fizz and buzz to the output string using both string constants..
                    sb.Append(Fizz + Buzz);
                }
                else if (i % 5 == 0)
                {
                    // If the current number is divisible by 5, append buzz to the output string using the corresponding string constant.
                    sb.Append(Buzz);
                }
                else if (i % 3 == 0)
                {
                    // If the current number is divisible by 3, append fizz to the output string using the corresponding string constant.
                    sb.Append(Fizz);
                }
                else
                {
                    // If the current number is not divisible by 15, 5, or 3, append the current number to the output string.
                    sb.Append(i);
                }
                // Add a space after each appended item to separate them.
                sb.Append(" ");
            }
            // After the for loop completes, return the output string with all trailing spaces trimmed.
            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Prints the output string along with a report listing how many times a string constant or integer was printed in the output.
        /// </summary>
        /// <returns>The output string from GetOutput() along with a report of occurrences of each string constant or integer</returns>
        public string GetReport()
        {
            // Create and initialize a string builder with the output string from GetOutput
            StringBuilder sb = new StringBuilder(GetOutput());
            
            // Get a count of each string constant using Regex to match the pattern in the
            // output string and save the count in an int.
            // For Fizz and Buzz, since each match within "fizzbuzz", use \b to only
            // match full words using word boundaries
            int fizzCount = Regex.Matches(sb.ToString(), "\\b" + Fizz + "\\b").Count;
            int buzzCount = Regex.Matches(sb.ToString(), "\\b" + Buzz + "\\b").Count;
            int fizzbuzzCount = Regex.Matches(sb.ToString(), Fizz + Buzz).Count;
            int luckyCount = Regex.Matches(sb.ToString(), Lucky).Count;
            // For integers match one or more integers
            int integerCount = Regex.Matches(sb.ToString(), "[0-9]+").Count;

            // Use append format to add the report to the output string and use newlines and tabs to format the counts
            sb.AppendFormat("\n\n\tfizz: {0}\n\tbuzz: {1}\n\tfizzbuzz: {2}\n\tlucky: {3}\n\tinteger: {4}", fizzCount, buzzCount, fizzbuzzCount, luckyCount, integerCount);

            // Return the output string and report
            return sb.ToString();
        }

    }
}
