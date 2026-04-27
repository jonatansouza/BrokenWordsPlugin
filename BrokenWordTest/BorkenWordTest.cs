using BrokenWordsPlugin;

namespace BrokenWordTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            var input = "In 1991, while studying computer science at University of Helsinki, Linus Torvalds began a project that later became the Linux kernel. He wrote the program specifically for the hardware he was using and independent of an operating system because he wanted to use the functions of his new PC with an 80386 processor. Development was done on MINIX using the GNU C Compiler.";
            
            var expectedOutput = "In 1991, while studying computer science\r\nat University of Helsinki, Linus\r\nTorvalds began a project that later\r\nbecame the Linux kernel. He wrote the\r\nprogram specifically for the hardware he\r\nwas using and independent of an\r\noperating system because he wanted to\r\nuse the functions of his new PC with an\r\n80386 processor. Development was done on\r\nMINIX using the GNU C Compiler.";


            var result = new BrokenWordBuilder()
                            .WithLength(40)
                            .WithInput(input);
          
            Assert.That(result.Process(), Is.EqualTo(expectedOutput));
        }

        [Test]
        public void Test2()
        {
            var result = new BrokenWordBuilder()
                            .WithLength(40)
                            .WithInput(string.Empty);


            Assert.Throws<ArgumentException>(() => result.Process(), "invalid length for lines, should be greater than 0");
        }

        [Test]
        public void Test3()
        {
            var result = new BrokenWordBuilder()
                            .WithLength(-1)
                            .WithInput("test unit");


            Assert.Throws<ArgumentException>(() => result.Process(), "input should be a valid string");
        }
    }
}
