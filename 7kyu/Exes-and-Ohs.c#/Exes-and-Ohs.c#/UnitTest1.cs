//Проверьте, одинаковое ли количество символов 'x' и 'o' в строке. Метод должен возвращать логическое значение и не учитывать регистр. Строка может содержать любые символы.

//Примеры ввода/вывода:

//XO("ooxx") => true
//XO("xooxx") => false
//XO("ooxXm") => true
//XO("zpzpzpp") => true // when no 'x' and 'o' is present should return true
//XO("zzoo") => false

using System.Linq;
using System;

namespace Exes_and_Ohs.c_
{
    public static class Kata
    {
        public static bool XO(string input)
        {
            int numX = 0;
            int numO = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == 'x' | input[i] == 'X') numX++;
                else if (input[i] == 'o' | input[i] == 'O') numO++;
            }
            return numX - numO == 0;
        }
    }
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestFixture]
        public class SolutionTest
        {
            [Test]
            [Order(1)]
            public void ExampleTests()
            {
                Assert.That(Kata.XO("xo"), Is.EqualTo(true));
                Assert.That(Kata.XO("xxOo"), Is.EqualTo(true));
                Assert.That(Kata.XO("xxxm"), Is.EqualTo(false));
                Assert.That(Kata.XO("Oo"), Is.EqualTo(false));
                Assert.That(Kata.XO("ooom"), Is.EqualTo(false));
            }
        }
    }
}