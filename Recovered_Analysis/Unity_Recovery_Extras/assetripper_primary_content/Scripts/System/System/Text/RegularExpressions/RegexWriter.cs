using System.Collections;
using System.Collections.Generic;

namespace System.Text.RegularExpressions;

internal sealed class RegexWriter
{
	internal int[] _intStack;

	internal int _depth;

	internal int[] _emitted;

	internal int _curpos;

	internal Dictionary<string, int> _stringhash;

	internal List<string> _stringtable;

	internal bool _counting;

	internal int _count;

	internal int _trackcount;

	internal Hashtable _caps;

	internal static RegexCode Write(RegexTree t)
	{
		return null;
	}

	private RegexWriter()
	{
	}

	internal void PushInt(int I)
	{
	}

	internal bool EmptyStack()
	{
		return false;
	}

	internal int PopInt()
	{
		return 0;
	}

	internal int CurPos()
	{
		return 0;
	}

	internal void PatchJump(int Offset, int jumpDest)
	{
	}

	internal void Emit(int op)
	{
	}

	internal void Emit(int op, int opd1)
	{
	}

	internal void Emit(int op, int opd1, int opd2)
	{
	}

	internal int StringCode(string str)
	{
		return 0;
	}

	internal ArgumentException MakeException(string message)
	{
		return null;
	}

	internal int MapCapnum(int capnum)
	{
		return 0;
	}

	internal RegexCode RegexCodeFromRegexTree(RegexTree tree)
	{
		return null;
	}

	internal void EmitFragment(int nodetype, RegexNode node, int CurIndex)
	{
	}
}
