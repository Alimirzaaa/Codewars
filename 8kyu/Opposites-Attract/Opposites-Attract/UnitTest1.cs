//Timmy & Sarah think they are in love, but around where they live, they will only know once they pick a flower each. If one of the flowers has an even number of petals and the other has an odd number of petals it means they are in love.

//Write a function that will take the number of petals of each flower and return true if they are in love and false if they aren't.

using System;
using System.Linq;


namespace Opposites_Attract
{
    public class LoveDetector
    {
        public static bool lovefunc(int flower1, int flower2)
        {

            return (flower1 % 2 == 0) && (flower2 % 2 != 0) || (flower2 % 2 == 0) && (flower1 % 2 != 0) ? true : false;
        }
    }
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestFixture]
        public class LoveTests
        {
            [Test, Order(1)]
            public void Test1()
            {
                Assert.That(LoveDetector.lovefunc(1, 4), Is.EqualTo(true));
            }

            [Test, Order(2)]
            public void Test2()
            {
                Assert.That(LoveDetector.lovefunc(2, 2), Is.EqualTo(false));
            }

            [Test, Order(3)]
            public void Test3()
            {
                Assert.That(LoveDetector.lovefunc(0, 1), Is.EqualTo(true));
            }

            [Test, Order(4)]
            public void Test4()
            {
                Assert.That(LoveDetector.lovefunc(0, 0), Is.EqualTo(false));
            }
        }
    }
}