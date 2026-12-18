using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03500))]
public class S03500Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03500();
        Assert.That(sut.MinimumCost([3, 1, 4], [4, 6, 6], 1), Is.EqualTo(110));
    }

    [Test]
    public void T2()
    {
        var sut = new S03500();
        Assert.That(sut.MinimumCost([4, 8, 5, 1, 14, 2, 2, 12, 1], [7, 2, 8, 4, 2, 2, 1, 1, 2], 7), Is.EqualTo(985));
    }
}