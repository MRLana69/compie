namespace System.Net.Http.Headers;

internal struct Token(Token.Type type, int startPosition, int endPosition)
{
	public enum Type
	{
		Error = 0,
		End = 1,
		Token = 2,
		QuotedString = 3,
		SeparatorEqual = 4,
		SeparatorSemicolon = 5,
		SeparatorSlash = 6,
		SeparatorDash = 7,
		SeparatorComma = 8,
		OpenParens = 9
	}

	public static readonly Token Empty;

	private readonly Type type = Type.Error;

	public int StartPosition { get; private set; } = 0;

	public int EndPosition { get; private set; } = 0;

	public Type Kind => Type.Error;

	public static implicit operator Type(Token token)
	{
		return Type.Error;
	}

	public override string ToString()
	{
		return null;
	}
}
