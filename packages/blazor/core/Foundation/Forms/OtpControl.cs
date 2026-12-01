namespace UiSdk.Core.Foundation.Forms;

public sealed class OtpControl
{
    public string Value { get; private set; } = "";

    public int Length { get; private set; } = 6;

    public void Configure(string? value, int length)
    {
        Length = Math.Max(1, length);
        Value = new string((value ?? "").Take(Length).ToArray());
    }

    public char? At(int index) => index < Value.Length ? Value[index] : null;

    public string SetAt(int index, char? character)
    {
        var chars = new char[Length];
        for (var slot = 0; slot < Length; slot++)
        {
            chars[slot] = slot < Value.Length ? Value[slot] : '\0';
        }

        chars[Math.Clamp(index, 0, Length - 1)] = character ?? '\0';
        Value = new string(chars).TrimEnd('\0');
        return Value;
    }
}
