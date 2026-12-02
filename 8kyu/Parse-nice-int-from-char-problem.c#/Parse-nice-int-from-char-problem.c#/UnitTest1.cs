//Вы спрашиваете маленькую девочку: «Сколько тебе лет?» Она всегда отвечает: «x лет», где x — случайное число от 0 до 9.

//Напишите программу, которая возвращает возраст девочки (от 0 до 9) в виде целого числа.

//Предполагается, что тестовая входная строка всегда корректна. Например, тестовой входной строкой может быть «1 год» или «5 лет». Первый символ в строке всегда числовой.

using System;

namespace Parse_nice_int_from_char_problem.c_
{
    public class Kata
    {
        public static int GetAge(string inputString)
        {
            string[] str = inputString.Split(' ');
            int age = Convert.ToInt32(str[0]);
            return age;

        }
    }
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestFixture]
        public class Test
        {
            [Test]
            public void BasicTests()
            {
                Assert.That(Kata.GetAge("3 years old"), Is.EqualTo(3));
                Assert.That(Kata.GetAge("4 years old"), Is.EqualTo(4));
                Assert.That(Kata.GetAge("9 years old"), Is.EqualTo(9));
            }
        }
    }
}