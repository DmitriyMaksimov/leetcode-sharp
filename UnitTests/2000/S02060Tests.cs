using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S02060))]
public class S02060Tests
{
    [Test]
    public void T1()
    {
        var sut = new S02060();
        Assert.That(sut.PossiblyEquals("internationalization", "i18n"), Is.True);
    }

    [Test]
    public void T2()
    {
        var sut = new S02060();
        Assert.That(sut.PossiblyEquals("l123e", "44"), Is.True);
    }

    [Test]
    public void T3()
    {
        var sut = new S02060();
        Assert.That(sut.PossiblyEquals("a5b", "c5b"), Is.False);
    }
}