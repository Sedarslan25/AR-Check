using NUnit.Framework;
namespace G24.Tests
{
    public class SessionStatsTests
    {
        [TestCase(0,0,"—")]
        [TestCase(0,4,"%0")]
        [TestCase(8,10,"%80")]
        [TestCase(2,3,"%67")]
        [TestCase(5,5,"%100")]
        public void Rates(int hit,int total,string value){Assert.AreEqual(value,SessionStats.Rate(hit,total));}
        [TestCase(0f,0)]
        [TestCase(.375f,1)]
        [TestCase(.625f,2)]
        [TestCase(.875f,3)]
        public void Slices(float angle,int expected){Assert.AreEqual(expected,SessionStats.Segment(angle,new[]{3,2,2,1},8));}
        [Test] public void Empty(){Assert.AreEqual(-1,SessionStats.Segment(0,new int[4],0));}
        [Test] public void FirstOnly(){
            var s=new SessionStats();s.Tick(1,false); s.Tick(.5f,true);s.Tick(1,true);
            Assert.AreEqual(1.5f,s.First);Assert.AreEqual(2.5f,s.Seconds);
        }
        [Test] public void Frames(){
            var s=new SessionStats();s.Tick(.5f,false);s.Pause();
            for(int i=0;i<32;i++)s.Tick(1f/32,false);
            Assert.AreEqual(32,s.Fps);Assert.AreEqual(-1,s.First);
        }
        [Test] public void Minutes(){Assert.AreEqual("02:14",SessionStats.Clock(134.2f));}
    }
}
