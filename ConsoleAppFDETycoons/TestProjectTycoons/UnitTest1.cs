using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ClassLibrary1;

namespace TestProjectTycoons
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public TestMyCodeForCal obj;
        public UnitTest1()
        {
            obj = new TestMyCodeForCal();
        }


        [Fact]
        public void TestForAddition()
        {
            int x = 1;
            int y = 2;
            int res = obj.Add(x, y);

            Assert.Equal(3, res);

        }
        [Fact]
        public void TestForMul()
        {
            int x = 3;
            int y = 4;
            int res = obj.Mul(x, y);

            Assert.Equal(12, res);
        }
        [Fact]
        public void TestForFalseAddition()
        {
            int x = 1;
            int y = 2;
            int res = obj.Add(x, y);
            Assert.NotEqual(4, res);
        }
        [Fact]
        public void TestForFalseMul()
        {
            int x = 3;
            int y = 4;
            int res = obj.Mul(x, y);
            Assert.NotEqual(13, res);
        }

    }

}
