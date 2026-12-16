using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S03738))]
public class S03738Tests
{
    [Test]
    public void T1()
    {
        var sut = new S03738();
        Assert.That(sut.LongestSubarray([1, 2, 3, 1, 2]), Is.EqualTo(4));
    }

    [Test]
    public void T2()
    {
        var sut = new S03738();
        Assert.That(sut.LongestSubarray([2, 2, 2, 2, 2]), Is.EqualTo(5));
    }
}