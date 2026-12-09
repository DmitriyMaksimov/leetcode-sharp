using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S02301))]
public class S02301Tests
{
    [Test]
    public void T1()
    {
        var sut = new S02301();
        Assert.That(sut.MatchReplacement("fool3e7bar", "leet", [['e', '3'], ['t', '7'], ['t', '8']]), Is.True);
    }

    [Test]
    public void T2()
    {
        var sut = new S02301();
        Assert.That(sut.MatchReplacement("fooleetbar", "f00l", [['o', '0']]), Is.False);
    }

    [Test]
    public void T3()
    {
        var sut = new S02301();
        Assert.That(sut.MatchReplacement("Fool33tbaR", "leetd", [['e', '3'], ['t', '7'], ['t', '8'], ['d', 'b'], ['p', 'b']]), Is.True);
    }
}