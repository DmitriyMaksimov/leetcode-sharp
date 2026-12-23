using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S02262))]
public class S02262Tests
{
    [Test]
    public void T1()
    {
        var sut = new S02262();
        Assert.That(sut.AppealSum("abbca"), Is.EqualTo(28));
    }

    [Test]
    public void T2()
    {
        var sut = new S02262();
        Assert.That(sut.AppealSum("code"), Is.EqualTo(20));
    }
}