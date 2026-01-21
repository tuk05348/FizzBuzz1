using FizzBuzz1NS;

namespace FizzBuzz1Tests
{
    [TestClass]
    public sealed class FizzBuzz1Tests
    {
        [TestMethod]
        public void SetRange_WithStartAndEnd_UpdatesStartAndEnd()
        {
            FizzBuzz1 fizzBuzz1 = new FizzBuzz1();
            fizzBuzz1.SetRange(1, 2);

            Assert.AreEqual(1, fizzBuzz1.StartNumber);
            Assert.AreEqual(2, fizzBuzz1.EndNumber);
        }
    }
}
