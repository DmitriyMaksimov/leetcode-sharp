using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03872))]
public class S03872Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03872();
        Assert.That(sut.LongestArithmetic([9, 7, 5, 10, 1]), Is.EqualTo(5));
    }

    [Test]
    public void T2()
    {
        var sut = new S03872();
        Assert.That(sut.LongestArithmetic([1, 2, 6, 7]), Is.EqualTo(3));
    }
}