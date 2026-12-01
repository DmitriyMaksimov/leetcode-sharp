using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S01201))]
public class S01201Tests
{
    [Test]
    public void T1()
    {
        var sut = new S01201();
        Assert.That(sut.NthUglyNumber(3, 2, 3, 5), Is.EqualTo(4));
    }

    [Test]
    public void T2()
    {
        var sut = new S01201();
        Assert.That(sut.NthUglyNumber(4, 2, 3, 4), Is.EqualTo(6));
    }

    [Test]
    public void T3()
    {
        var sut = new S01201();
        Assert.That(sut.NthUglyNumber(5, 2, 11, 13), Is.EqualTo(10));
    }
}