using FizzBuzz1NS;
using System.Text;

namespace FizzBuzz2NS
{
    public class FizzBuzz2 : FizzBuzz1
    {
        public const string Lucky = "lucky";

        public override string GetOutput()
        {
            // Create a new string builder to build our output string
            StringBuilder sb = new StringBuilder();

            // Iterate across the range set by SetRange inclusively
            for (int i = StartNumber; i <= EndNumber; i++)
            {
                if(i.ToString().Contains('3'))
                {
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

        public string GetReport()
        {
            return "";
        }

    }
}
