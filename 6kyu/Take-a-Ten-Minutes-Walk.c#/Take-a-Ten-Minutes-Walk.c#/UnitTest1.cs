//Вы живете в городе Картезия, где все дороги проложены в виде идеальной сетки. 
//Вы пришли на встречу на десять минут раньше, поэтому решили воспользоваться возможностью и немного прогуляться. 
//В городе есть приложение для генерации маршрутов, которое устанавливается на телефон. 
//Каждый раз, когда вы нажимаете кнопку, оно отправляет вам набор однобуквенных строк, обозначающих направление движения (например, ['n', 's', 'w', 'e']). 
//Вы всегда проходите только один квартал за каждую букву (в любом направлении), и вы знаете, что на преодоление одного городского квартала у вас уходит одна минута, поэтому создайте функцию, которая будет возвращать true, если прогулка, предложенная приложением, займет у вас ровно десять минут (вы же не хотите прийти раньше или опоздать!) и, конечно же, вернет вас в исходную точку. В противном случае верните false.

//Примечание: вы всегда будете получать корректный массив, содержащий случайный набор букв, обозначающих направление движения (только 'n', 's', 'e' или 'w'). 
//Вы никогда не получите пустой массив (это не прогулка, это стояние на месте!).


using System;
using System.Linq;

namespace Take_a_Ten_Minutes_Walk.c_
{
    public class Kata
    {
        public static bool IsValidWalk(string[] walk)
        {
            int wLen = walk.Length;
            int[] nsArr = new int[wLen];
            int[] ewArr = new int[wLen];
            if (walk.Length == 10)
            {
                for (int i = 0; i < wLen; i++)
                {
                    if (walk[i] == "n")
                    {
                        nsArr[i] = 1;
                    }
                    else if (walk[i] == "s")
                    {
                        nsArr[i] = -1;
                    }
                    else if (walk[i] == "e")
                    {
                        ewArr[i] = 1;
                    }
                    else if (walk[i] == "w")
                    {
                        ewArr[i] = -1;
                    }
                }
                bool isValid = (nsArr.Sum() == 0) & (ewArr.Sum() == 0);
                return isValid;
            }
            else return false;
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
            public void SampleTests()
            {
                Assert.That(Kata.IsValidWalk(new string[] { "n", "s", "n", "s", "n", "s", "n", "s", "n", "s" }), Is.True, "should return true");
                Assert.That(Kata.IsValidWalk(new string[] { "w", "e", "w", "e", "w", "e", "w", "e", "w", "e", "w", "e" }), Is.False, "should return false");
                Assert.That(Kata.IsValidWalk(new string[] { "w" }), Is.False, "should return false");
                Assert.That(Kata.IsValidWalk(new string[] { "n", "n", "n", "s", "n", "s", "n", "s", "n", "s" }), Is.False, "should return false");
            }
        }
    }
}