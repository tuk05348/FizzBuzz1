using FizzBuzz1NS;
using FizzBuzz2NS;

namespace FizzBuzz1Tests
{

    [TestClass]
    public sealed class FizzBuzzTests
    {
        public const string FizzString = "1 2 fizz 4 buzz fizz 7 8 fizz buzz 11 fizz 13 14 fizzbuzz 16 17 fizz 19 buzz";
        public const string FizzString2 = "1 2 lucky 4 buzz fizz 7 8 fizz buzz 11 fizz lucky 14 fizzbuzz 16 17 fizz 19 buzz";
        public const string ReportString = FizzString2 + "\n\n\tfizz: 4\n\tbuzz: 3\n\tfizzbuzz: 1\n\tlucky: 2\n\tinteger: 10";

        [TestMethod]
        public void SetRange_WithValidStartAndEnd_UpdatesStartAndEnd()
        {
            FizzBuzz1 fizzBuzz1 = new FizzBuzz1();
            fizzBuzz1.SetRange(1, 2);

            Assert.AreEqual(1, fizzBuzz1.StartNumber);
            Assert.AreEqual(2, fizzBuzz1.EndNumber);
        }

        [TestMethod]
        public void SetRange_WithInvalidRange_ThrowsArgumentException()
        {
            FizzBuzz1 fizzBuzz1 = new FizzBuzz1();
            
            try
            {
                fizzBuzz1.SetRange(2, 1);
            }
            catch (ArgumentException e)
            {
                StringAssert.Contains(e.Message, FizzBuzz1.InvalidRangeMessage);
                return;
            }

            Assert.Fail("The expected exception was not thrown");
        }

        [TestMethod]
        public void FizzBuzz1_GetOutput_WithFactorsOfThreeAndFiveAndFifteen_PrintsFizzAndBuzz()
        {
            FizzBuzz1 fizzBuzz1 = new FizzBuzz1();
            fizzBuzz1.SetRange(1, 20);

            Assert.AreEqual(FizzString, fizzBuzz1.GetOutput());
        }

        [TestMethod]
        public void FizzBuzz2_GetOutput_NumbersContainingThree_PrintsFizzAndBuzzAndLucky()
        {
            FizzBuzz2 fizzBuzz2 = new FizzBuzz2();
            fizzBuzz2.SetRange(1, 20);

            Assert.AreEqual(FizzString2, fizzBuzz2.GetOutput());
        }

        [TestMethod]
        public void FizzBuzz2_GetReport_AllNumbers_PrintsOccurrencesOfEachStringOrInt()
        {
            FizzBuzz2 fizzBuzz2 = new FizzBuzz2();
            fizzBuzz2.SetRange(1, 20);

            Assert.AreEqual(ReportString, fizzBuzz2.GetReport());
        }

    }
}
