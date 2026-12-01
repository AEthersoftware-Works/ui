namespace UiSdk.Core.Foundation.Pointer;

public sealed class DragSession
{
    private double _origin;
    private double _startValue;

    public bool IsDragging { get; private set; }

    public void Start(double pointer, double value)
    {
        IsDragging = true;
        _origin = pointer;
        _startValue = value;
    }

    public double Move(double pointer)
    {
        if (!IsDragging)
        {
            return _startValue;
        }

        return _startValue + (pointer - _origin);
    }

    public void End() => IsDragging = false;
}
