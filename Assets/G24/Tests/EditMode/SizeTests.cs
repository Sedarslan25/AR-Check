using NUnit.Framework;
namespace G24.Tests
{
    public class SizeTests
    {
        [TestCase(100,200,.24f)]
        [TestCase(100,50,.06f)]
        [TestCase(100,10,.03f)]
        [TestCase(100,800,.48f)]
        [TestCase(0,100,.12f)]
        [TestCase(100,0,.12f)]
        [TestCase(100,float.NaN,.12f)]
        public void Scale(float start,float current,float expected)
        {
            Assert.AreEqual(expected,SizeRule.Pinch(.12f,start,current),.0001f);
        }
    }
}
