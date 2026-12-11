using System.Collections.Generic;

namespace System.Text.RegularExpressions;

internal sealed class RegexNode
{
	internal int _type;

	internal List<RegexNode> _children;

	internal string _str;

	internal char _ch;

	internal int _m;

	internal int _n;

	internal RegexOptions _options;

	internal RegexNode _next;

	internal RegexNode(int type, RegexOptions options)
	{
	}

	internal RegexNode(int type, RegexOptions options, char ch)
	{
	}

	internal RegexNode(int type, RegexOptions options, string str)
	{
	}

	internal RegexNode(int type, RegexOptions options, int m)
	{
	}

	internal RegexNode(int type, RegexOptions options, int m, int n)
	{
	}

	internal bool UseOptionR()
	{
		return false;
	}

	internal RegexNode ReverseLeft()
	{
		return null;
	}

	internal void MakeRep(int type, int min, int max)
	{
	}

	internal RegexNode Reduce()
	{
		return null;
	}

	internal RegexNode StripEnation(int emptyType)
	{
		return null;
	}

	internal RegexNode ReduceGroup()
	{
		return null;
	}

	internal RegexNode ReduceRep()
	{
		return null;
	}

	internal RegexNode ReduceSet()
	{
		return null;
	}

	internal RegexNode ReduceAlternation()
	{
		return null;
	}

	internal RegexNode ReduceConcatenation()
	{
		return null;
	}

	internal RegexNode MakeQuantifier(bool lazy, int min, int max)
	{
		return null;
	}

	internal void AddChild(RegexNode newChild)
	{
	}

	internal RegexNode Child(int i)
	{
		return null;
	}

	internal int ChildCount()
	{
		return 0;
	}

	internal int Type()
	{
		return 0;
	}
}
