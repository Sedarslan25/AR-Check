using NUnit.Framework;
namespace G24.Tests
{
 public class ScenarioTests
 {
    [TestCase(0,0,false)] [TestCase(0,1,true)] [TestCase(0,2,false)]
    [TestCase(1,0,true)] [TestCase(1,1,false)] [TestCase(1,2,false)]
    [TestCase(2,0,false)] [TestCase(2,1,false)] [TestCase(2,2,true)]
    [TestCase(3,0,false)] [TestCase(3,1,true)] [TestCase(3,2,false)]
    public void Options(int id,int choice,bool correct){
        var s=new ScenarioEngine();s.Open(id);
        Assert.AreEqual(new[]{LabIssue.Permission,LabIssue.Surface,LabIssue.Position,LabIssue.Motion}[id],s.Before);
        s.Answer(choice);Assert.AreEqual(correct,s.Passed);
        Assert.AreEqual(correct?LabIssue.None:s.Before,s.After);
        if(!correct) Assert.IsNotEmpty(ScenarioEngine.Hints[id*3+choice]);
    }
    [Test] public void Retry(){
        var s=new ScenarioEngine();s.Open(1);s.Answer(2);s.Answer(0);
        Assert.IsTrue(s.Passed);Assert.AreEqual(1,s.Completed);
    }
    [Test] public void Progress(){
        var s=new ScenarioEngine();
        for(int j=0;j<2;j++) for(int i=0;i<4;i++){
            s.Open(i);s.Answer(new[]{1,0,2,1}[i]);s.Back();
            Assert.IsTrue(s.Done[i]);
        }
        Assert.AreEqual(4,s.Completed);
        Assert.AreEqual(0,new ScenarioEngine().Completed);
    }
 }
}
