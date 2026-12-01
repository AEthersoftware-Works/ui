namespace UiSdk.Core.Foundation.Focus;

public static class RovingFocus
{
    public static int Step(string key, bool horizontal, bool rightToLeft)
    {
        var next = key is "ArrowRight" or "ArrowDown" ? 1 : key is "ArrowLeft" or "ArrowUp" ? -1 : 0;
        if (next == 0)
        {
            return key switch
            {
                "Home" => int.MinValue,
                "End" => int.MaxValue,
                _ => 0,
            };
        }

        var horizontalKey = key is "ArrowLeft" or "ArrowRight";
        if (horizontal && !horizontalKey || !horizontal && horizontalKey)
        {
            return 0;
        }

        return rightToLeft && horizontalKey ? -next : next;
    }

    public static int Index(int current, int count, int step, bool loop)
    {
        if (count == 0)
        {
            return 0;
        }

        if (step == int.MinValue)
        {
            return 0;
        }

        if (step == int.MaxValue)
        {
            return count - 1;
        }

        var next = current + step;
        if (loop)
        {
            return (next % count + count) % count;
        }

        return Math.Clamp(next, 0, count - 1);
    }
}
