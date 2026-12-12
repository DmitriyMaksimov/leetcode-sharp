using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03732))]
public class S03732Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03732();
        Assert.That(sut.MaxProduct([-5, 7, 0]), Is.EqualTo(3500000));
    }

    [Test]
    public void T2()
    {
        var sut = new S03732();
        Assert.That(sut.MaxProduct([-4, -2, -1, -3]), Is.EqualTo(1200000));
    }

    [Test]
    public void T3()
    {
        var sut = new S03732();
        Assert.That(sut.MaxProduct([0, 10, 0]), Is.Zero);
    }
}