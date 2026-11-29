using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S02076))]
public class S02076Tests
{
    [Test]
    public void T1()
    {
        var sut = new S02076();
        Assert.That(sut.FriendRequests(3, [[0, 1]], [[0, 2], [2, 1]]), Is.EqualTo([true, false]));
    }

    [Test]
    public void T2()
    {
        var sut = new S02076();
        Assert.That(sut.FriendRequests(3, [[0, 1]], [[1, 2], [0, 2]]), Is.EqualTo([true, false]));
    }

    [Test]
    public void T3()
    {
        var sut = new S02076();
        Assert.That(sut.FriendRequests(5, [[0, 1], [1, 2], [2, 3]], [[0, 4], [1, 2], [3, 1], [3, 4]]), Is.EqualTo([true, false, true, false]));
    }
}