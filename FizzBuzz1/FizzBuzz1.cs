namespace FizzBuzz1NS
{

    public class FizzBuzz1
    {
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
            StartNumber = startNumber;
            EndNumber = endNumber;
        }

        public string GetOutput()
        {
            return "";
        }

    }
}
