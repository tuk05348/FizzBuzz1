using System.Text;

namespace FizzBuzz1NS
{
    /// <summary>
    /// This class runs the classic FizzBuzz coding exercise in the C# Language.
    /// </summary>
    public class FizzBuzz1
    {
        /// <summary>
        /// Error message printed for when the user has submitted an invalid range to the SetRange method.
        /// </summary>
        public const string InvalidRangeMessage = "Invalid range: StartNumber is greater than EndNumber.";
        /// <summary>
        /// Fizz string used by GetOutput for factors of 3.
        /// </summary>
        public const string Fizz = "fizz";
        /// <summary>
        /// Buzz string used by GetOutput for factors of 5.
        /// </summary>
        public const string Buzz = "buzz";

        /// <summary>
        /// Starting number for inclusive range used by GetOuput.
        /// </summary>
        public int StartNumber { get; private set; }
        /// <summary>
        /// Ending number for inclusive range used by GetOuput
        /// </summary>
        public int EndNumber { get; private set; }

        /// <summary>
        /// No argument constructor to create an instance of the FizzBuzz1 class.
        /// </summary>
        public FizzBuzz1() { }

        /// <summary>
        /// SetRange method which sets the range of the output returned by GetOuput.
        /// Takes in a startNumber and endNumber to be assigned to the start and end of the range. 
        /// </summary>
        /// <param name="startNumber">The start of the inclusive range.</param>
        /// <param name="endNumber">The end of the inclusive range.</param>
        /// <exception cref="ArgumentException">Thrown when an invalid range is given, i.e. the startNumber is greater than the endNumber.</exception>
        public void SetRange(int startNumber, int endNumber)
        {
            // If the startNumber is greater than the end number, throw an Argument exception with the invalid range error message.
            // Range can only increase from the start, if the end number is lower than the start that range is impossible.
            if(startNumber > endNumber)
            {
                throw new ArgumentException(InvalidRangeMessage);
            }
            
            // Set the Start and EndNumbers respectively with the given parameters
            StartNumber = startNumber;
            EndNumber = endNumber;
        }

        /// <summary>
        /// Prints each number in an inclusive range using the Start and EndNumbers set by SetRange.
        /// If the current number is a factor of 15, print fizzbuzz.
        /// If the current number is a factor of 5, print buzz.
        /// If the current number is a factor of 3, print fizz.
        /// If the current number is not a factor of 15, 5, or 3, print the number as is.
        /// </summary>
        /// <returns>A space separated list of numbers/strings within the inclusive range.</returns>
        public virtual string GetOutput()
        {
            // Create a new string builder to build our output string
            StringBuilder sb = new StringBuilder();

            // Iterate across the range set by SetRange inclusively
            for(int i=StartNumber; i<=EndNumber; i++)
            {
                if(i%15 == 0)
                {
                    // If the current number is divisible by 15, append fizz and buzz to the output string using both string constants..
                    sb.Append(Fizz + Buzz);
                }
                else if(i%5 == 0)
                {
                    // If the current number is divisible by 5, append buzz to the output string using the corresponding string constant.
                    sb.Append(Buzz);
                }
                else if(i%3 == 0)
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

    }
}
