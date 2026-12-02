//Deoxyribonucleic acid(DNA) is a chemical found in the nucleus of cells and carries the "instructions" for the development and functioning of living organisms.

//If you want to know more: http://en.wikipedia.org/wiki/DNA

//In DNA strings, symbols "A" and "T" are complements of each other, as "C" and "G". Your function receives one side of the DNA (string, except for Haskell); you need to return the other complementary side. DNA strand is never empty or there is no DNA at all (again, except for Haskell).

//More similar exercise are found here: http://rosalind.info/problems/list-view/ (source)

//Example: (input-- > output)

//"ATTGC"-- > "TAACG"
//"GTAT"-- > "CATA"

namespace Complementary_DNA.c_
{
    public class DnaStrand
    {
        public static string MakeComplement(string dna)
        {
            String revDNA = dna.Replace("A", "t");
            revDNA = revDNA.Replace("T", "A");
            revDNA = revDNA.Replace("t", "T");
            revDNA = revDNA.Replace("C", "g");
            revDNA = revDNA.Replace("G", "C");
            revDNA = revDNA.Replace("g", "G");
            return revDNA;
        }
    }
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestFixture]
        public class DnaStrandTest
        {
            [TestCase("AAAA", "TTTT")]
            [TestCase("ATTGC", "TAACG")]
            [TestCase("GTAT", "CATA")]
            [TestCase("AAGG", "TTCC")]
            [TestCase("CGCG", "GCGC")]
            [TestCase("ATTGC", "TAACG")]
            [TestCase("GTATCGATCGATCGATCGATTATATTTTCGACGAGATTTAAATATATATATATACGAGAGAATACAGATAGACAGATTA", "CATAGCTAGCTAGCTAGCTAATATAAAAGCTGCTCTAAATTTATATATATATATGCTCTCTTATGTCTATCTGTCTAAT")]
            public void SampleTests(string dna, string expected)
            {
                Assert.That(DnaStrand.MakeComplement(dna), Is.EqualTo(expected));
            }
        }
    }
}