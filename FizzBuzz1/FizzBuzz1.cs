using System.Text;

namespace FizzBuzz1NS
{

    public class FizzBuzz1
    {

        public const string InvalidRangeMessage = "Invalid range: StartNumber is greater than EndNumber.";
        
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }

        public FizzBuzz1() { }

        public FizzBuzz1(int startNumber, int endNumber)
        {
            StartNumber = startNumber;
            EndNumber = endNumber;
        }

        public void SetRange(int startNumber, int endNumber)
        {
            if(startNumber > endNumber)
            {
                throw new ArgumentException(InvalidRangeMessage);
            }

            StartNumber = startNumber;
            EndNumber = endNumber;
        }

        public string GetOutput()
        {
            StringBuilder sb = new StringBuilder();

            for(int i=StartNumber; i<=EndNumber; i++)
            {
                if(i%15 == 0)
                {
                    sb.Append("fizzbuzz ");
                }
                else if(i%5 == 0)
                {
                    sb.Append("buzz ");
                }
                else if(i%3 == 0)
                {
                    sb.Append("fizz ");
                }
                else
                {
                    sb.Append(i + " ");
                }
            }
            return sb.ToString().TrimEnd();
        }

    }
}
