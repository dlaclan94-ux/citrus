using Citrus.Core;

namespace Citrus.Core.Tests;

public class RadialFitTests
{
    // RadialMenuWindow 의 조각 치수
    const double Inner = 52, Outer = 138, Gap = 5;

    static bool Fits(double radius, int index, int count, double width, double height, double dy = 0)
    {
        var sweep = 2 * Math.PI / count;
        var mid = index * sweep;
        return RadialFit.BoxFits(radius * Math.Sin(mid), -radius * Math.Cos(mid) + dy, width, height, mid, sweep, Inner, Outer, Gap);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(9)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    public void Label_and_icon_fit_every_slice(int count)
    {
        for (var i = 0; i < count; i++)
        {
            Assert.True(Fits(113, i, count, 40, 8.5), $"이름 {i}/{count}");
            Assert.True(Fits(80, i, count, 14, 14), $"아이콘 {i}/{count}");
        }
    }

    [Fact]
    public void Box_above_the_middle_overflows_a_narrow_side_slice()
    {
        // 옆 조각에서 위로 치우친 상자: 4칸이면 들어가지만 13칸이면 넘친다
        Assert.True(Fits(97, 1, 4, 15, 15, -18.5));
        Assert.False(Fits(97, 3, 13, 15, 15, -18.5));
    }

    [Fact]
    public void Box_outside_the_ring_does_not_fit()
    {
        Assert.False(Fits(135, 0, 4, 20, 10));
        Assert.False(Fits(54, 0, 4, 20, 10));
    }

    [Fact]
    public void Single_slice_has_no_sides()
    {
        Assert.True(Fits(97, 0, 1, 60, 40));
    }
}
