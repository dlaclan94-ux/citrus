namespace Citrus.Core;

/// <summary>
/// 원형 메뉴의 글자·아이콘 상자가 조각 안에 들어가는지 계산한다.
/// 좌표는 원 중심이 (0, 0) 이고 y 는 아래로 커진다. 각도는 위쪽이 0, 시계 방향으로 커진다.
/// </summary>
public static class RadialFit
{
    /// <summary>
    /// 가운데가 (x, y) 인 width × height 상자의 네 모서리가 모두 조각 안에 있는지.
    /// 조각은 가운데 각도가 mid, 폭이 sweep 이고, 양 옆선은 이웃과의 틈(gap)의 절반만큼 안으로 밀려 있다.
    /// </summary>
    public static bool BoxFits(double x, double y, double width, double height, double mid, double sweep, double inner, double outer, double gap)
    {
        foreach (var px in new[] { x - width / 2, x + width / 2 })
        foreach (var py in new[] { y - height / 2, y + height / 2 })
        {
            var radius = Math.Sqrt(px * px + py * py);
            if (radius < inner || radius > outer)
                return false;

            // 조각이 하나면(고리 전체) 옆선이 없다
            if (sweep >= 2 * Math.PI)
                continue;

            var off = Math.Abs(Math.IEEERemainder(Math.Atan2(px, -py) - mid, 2 * Math.PI));
            var toSide = sweep / 2 - off;
            if (toSide <= 0 || (toSide < Math.PI / 2 && radius * Math.Sin(toSide) < gap / 2))
                return false;
        }
        return true;
    }
}
