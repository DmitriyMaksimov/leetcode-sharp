using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03530))]
public class S03530Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03530();
        Assert.That(sut.MaxProfit(2, [[0, 1]], [2, 3]), Is.EqualTo(8));
    }

    [Test]
    public void T2()
    {
        var sut = new S03530();
        Assert.That(sut.MaxProfit(3, [[0, 1], [0, 2]], [1, 6, 3]), Is.EqualTo(25));
    }
}