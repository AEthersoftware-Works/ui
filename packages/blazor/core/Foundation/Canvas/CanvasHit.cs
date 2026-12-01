namespace UiSdk.Core.Foundation.Canvas;

public readonly record struct Point(double X, double Y);

public static class CanvasHit
{
    public static bool Contains(Point point, double x, double y, double width, double height) =>
        point.X >= x && point.Y >= y && point.X <= x + width && point.Y <= y + height;
}
