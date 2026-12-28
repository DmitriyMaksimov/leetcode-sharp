using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03964))]
public class S03964Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03964();
        Assert.That(sut.MinLights([0, 0, 0, 0]), Is.EqualTo(2));
    }

    [Test]
    public void T2()
    {
        var sut = new S03964();
        Assert.That(sut.MinLights([0, 0, 0, 2, 0]), Is.EqualTo(1));
    }
}