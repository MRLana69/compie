namespace System.Text.RegularExpressions;

internal sealed class RegexFCD
{
	private int[] _intStack;

	private int _intDepth;

	private RegexFC[] _fcStack;

	private int _fcDepth;

	private bool _skipAllChildren;

	private bool _skipchild;

	private bool _failed;

	internal static RegexPrefix FirstChars(RegexTree t)
	{
		return null;
	}

	internal static RegexPrefix Prefix(RegexTree tree)
	{
		return null;
	}

	internal static int Anchors(RegexTree tree)
	{
		return 0;
	}

	private static int AnchorFromType(int type)
	{
		return 0;
	}

	private RegexFCD()
	{
	}

	private void PushInt(int I)
	{
	}

	private bool IntIsEmpty()
	{
		return false;
	}

	private int PopInt()
	{
		return 0;
	}

	private void PushFC(RegexFC fc)
	{
	}

	private bool FCIsEmpty()
	{
		return false;
	}

	private RegexFC PopFC()
	{
		return null;
	}

	private RegexFC TopFC()
	{
		return null;
	}

	private RegexFC RegexFCFromRegexTree(RegexTree tree)
	{
		return null;
	}

	private void SkipChild()
	{
	}

	private void CalculateFC(int NodeType, RegexNode node, int CurIndex)
	{
	}
}
