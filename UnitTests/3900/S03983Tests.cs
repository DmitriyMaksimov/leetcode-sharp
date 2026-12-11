using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03983))]
public class S03983Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03983();
        Assert.That(sut.CanMakeSubsequence("cat", "chat"), Is.True);
    }

    [Test]
    public void T2()
    {
        var sut = new S03983();
        Assert.That(sut.CanMakeSubsequence("plane", "apple"), Is.False);
    }
}