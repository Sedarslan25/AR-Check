using NUnit.Framework;
namespace G24.Tests
{
    public class AdviceTests
    {
        [TestCase(true,false,false,false,false,"",0,0,LabIssue.None,LabIssue.Unsupported)]
        [TestCase(false,false,true,false,false,"",0,9,LabIssue.None,LabIssue.Permission)]
        [TestCase(false,true,false,false,false,"",0,9,LabIssue.None,LabIssue.Configuration)]
        [TestCase(false,true,true,false,false,"",0,1,LabIssue.None,LabIssue.None)]
        [TestCase(false,true,true,false,false,"",0,9,LabIssue.None,LabIssue.Frames)]
        [TestCase(false,true,true,true,false,"InsufficientLight",0,9,LabIssue.None,LabIssue.Light)]
        [TestCase(false,true,true,true,false,"ExcessiveMotion",0,9,LabIssue.None,LabIssue.Motion)]
        [TestCase(false,true,true,true,false,"InsufficientFeatures",0,9,LabIssue.None,LabIssue.Features)]
        [TestCase(false,true,true,true,false,"",0,9,LabIssue.None,LabIssue.Tracking)]
        [TestCase(false,true,true,true,true,"",0,7,LabIssue.None,LabIssue.None)]
        [TestCase(false,true,true,true,true,"",0,8,LabIssue.None,LabIssue.Surface)]
        [TestCase(false,true,true,true,true,"",0,2,LabIssue.Miss,LabIssue.Surface)]
        [TestCase(false,true,true,true,true,"",1,9,LabIssue.Miss,LabIssue.Miss)]
        [TestCase(false,true,true,true,true,"",1,9,LabIssue.Position,LabIssue.Position)]
        [TestCase(false,true,true,true,true,"",1,9,LabIssue.None,LabIssue.None)]
        public void Diagnose(bool unsupported,bool permission,bool configured,bool live,bool tracking,string reason,int count,int time,LabIssue last,LabIssue expected)
        {
            var actual=LabAdvice.Evaluate(unsupported,permission,configured,live,tracking,reason,count,time,last);
            Assert.AreEqual(expected,actual);
            if(actual!=LabIssue.None){
                Assert.IsNotEmpty(LabAdvice.Titles[(int)actual]);
                Assert.IsNotEmpty(LabAdvice.Tips[(int)actual]);
            }
        }
    }
}
