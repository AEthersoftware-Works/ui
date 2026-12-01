namespace UiSdk.Core.Foundation.Image;

public sealed class CropRect
{
    public double X { get; init; }

    public double Y { get; init; }

    public double Width { get; init; }

    public double Height { get; init; }
}

public sealed class CropControl
{
    public CropRect Crop { get; private set; } = new() { X = 10, Y = 10, Width = 80, Height = 80 };

    public double? AspectRatio { get; private set; }

    public void Configure(CropRect? crop, double? aspectRatio, double imageWidth, double imageHeight)
    {
        AspectRatio = aspectRatio;
        Crop = crop ?? Default(aspectRatio, imageWidth, imageHeight);
        Crop = Fit(Crop, aspectRatio, imageWidth, imageHeight);
    }

    public bool Nudge(double dx, double dy, double imageWidth, double imageHeight)
    {
        var next = Fit(
            new CropRect
            {
                X = Crop.X + dx,
                Y = Crop.Y + dy,
                Width = Crop.Width,
                Height = Crop.Height,
            },
            AspectRatio,
            imageWidth,
            imageHeight
        );
        if (Same(next, Crop))
        {
            return false;
        }

        Crop = next;
        return true;
    }

    public static CropRect Default(double? aspectRatio, double imageWidth, double imageHeight)
    {
        var width = imageWidth * 0.8;
        var height = aspectRatio is > 0 ? width / aspectRatio.Value : imageHeight * 0.8;
        if (height > imageHeight)
        {
            height = imageHeight * 0.8;
            width = aspectRatio is > 0 ? height * aspectRatio.Value : width;
        }

        return new CropRect
        {
            X = (imageWidth - width) / 2,
            Y = (imageHeight - height) / 2,
            Width = width,
            Height = height,
        };
    }

    public static CropRect Fit(CropRect crop, double? aspectRatio, double imageWidth, double imageHeight)
    {
        var width = Math.Min(crop.Width, imageWidth);
        var height = aspectRatio is > 0 ? width / aspectRatio.Value : Math.Min(crop.Height, imageHeight);
        if (height > imageHeight)
        {
            height = imageHeight;
            width = aspectRatio is > 0 ? height * aspectRatio.Value : width;
        }

        return new CropRect
        {
            X = Math.Clamp(crop.X, 0, Math.Max(0, imageWidth - width)),
            Y = Math.Clamp(crop.Y, 0, Math.Max(0, imageHeight - height)),
            Width = width,
            Height = height,
        };
    }

    private static bool Same(CropRect left, CropRect right) =>
        left.X == right.X && left.Y == right.Y && left.Width == right.Width && left.Height == right.Height;
}
