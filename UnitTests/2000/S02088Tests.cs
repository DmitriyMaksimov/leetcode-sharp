using leetcode_sharp;

namespace UnitTests;

[TestFixture]
[TestOf(typeof(S02088))]
public class S02088Tests
{
    [Test]
    public void T1()
    {
        var sut = new S02088();
        Assert.That(sut.CountPyramids([[0, 1, 1, 0], [1, 1, 1, 1]]), Is.EqualTo(2));
    }

    [Test]
    public void T2()
    {
        var sut = new S02088();
        Assert.That(sut.CountPyramids([[1, 1, 1], [1, 1, 1]]), Is.EqualTo(2));
    }

    [Test]
    public void T3()
    {
        var sut = new S02088();
        Assert.That(sut.CountPyramids([[1, 1, 1, 1, 0], [1, 1, 1, 1, 1], [1, 1, 1, 1, 1], [0, 1, 0, 0, 1]]), Is.EqualTo(13));
    }

    [Test]
    public void T4()
    {
        var sut = new S02088();
        Assert.That(sut.CountPyramids([[0,1,1,1,0],[1,1,1,1,1],[1,1,1,1,1],[1,0,1,0,1]]), Is.EqualTo(13));
    }
}