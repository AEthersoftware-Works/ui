namespace UiSdk.Core.Foundation.Forms;

public sealed class TokenInputControl
{
    private readonly List<string> _tokens = [];

    public IReadOnlyList<string> Tokens => _tokens;

    public void Set(IEnumerable<string> tokens)
    {
        _tokens.Clear();
        _tokens.AddRange(tokens.Where(token => token.Length > 0).Distinct());
    }

    public bool Add(string token)
    {
        var trimmed = token.Trim();
        if (trimmed.Length == 0 || _tokens.Contains(trimmed))
        {
            return false;
        }

        _tokens.Add(trimmed);
        return true;
    }

    public bool Remove(string token) => _tokens.Remove(token);
}
