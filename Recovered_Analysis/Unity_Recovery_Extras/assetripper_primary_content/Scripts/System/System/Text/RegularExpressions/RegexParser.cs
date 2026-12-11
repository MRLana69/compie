using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Text.RegularExpressions;

internal sealed class RegexParser
{
	internal RegexNode _stack;

	internal RegexNode _group;

	internal RegexNode _alternation;

	internal RegexNode _concatenation;

	internal RegexNode _unit;

	internal string _pattern;

	internal int _currentPos;

	internal CultureInfo _culture;

	internal int _autocap;

	internal int _capcount;

	internal int _captop;

	internal int _capsize;

	internal Hashtable _caps;

	internal Hashtable _capnames;

	internal int[] _capnumlist;

	internal List<string> _capnamelist;

	internal RegexOptions _options;

	internal List<RegexOptions> _optionsStack;

	internal bool _ignoreNextParen;

	internal static readonly byte[] _category;

	internal static RegexTree Parse(string re, RegexOptions op)
	{
		return null;
	}

	internal static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op)
	{
		return null;
	}

	private RegexParser(CultureInfo culture)
	{
	}

	internal void SetPattern(string Re)
	{
	}

	internal void Reset(RegexOptions topopts)
	{
	}

	internal RegexNode ScanRegex()
	{
		return null;
	}

	internal RegexNode ScanReplacement()
	{
		return null;
	}

	internal RegexCharClass ScanCharClass(bool caseInsensitive)
	{
		return null;
	}

	internal RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly)
	{
		return null;
	}

	internal RegexNode ScanGroupOpen()
	{
		return null;
	}

	internal void ScanBlank()
	{
	}

	internal RegexNode ScanBackslash()
	{
		return null;
	}

	internal RegexNode ScanBasicBackslash()
	{
		return null;
	}

	internal RegexNode ScanDollar()
	{
		return null;
	}

	internal string ScanCapname()
	{
		return null;
	}

	internal char ScanOctal()
	{
		return '\0';
	}

	internal int ScanDecimal()
	{
		return 0;
	}

	internal char ScanHex(int c)
	{
		return '\0';
	}

	internal static int HexDigit(char ch)
	{
		return 0;
	}

	internal char ScanControl()
	{
		return '\0';
	}

	internal bool IsOnlyTopOption(RegexOptions option)
	{
		return false;
	}

	internal void ScanOptions()
	{
	}

	internal char ScanCharEscape()
	{
		return '\0';
	}

	internal string ParseProperty()
	{
		return null;
	}

	internal int TypeFromCode(char ch)
	{
		return 0;
	}

	internal static RegexOptions OptionFromCode(char ch)
	{
		return RegexOptions.None;
	}

	internal void CountCaptures()
	{
	}

	internal void NoteCaptureSlot(int i, int pos)
	{
	}

	internal void NoteCaptureName(string name, int pos)
	{
	}

	internal void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames)
	{
	}

	internal void AssignNameSlots()
	{
	}

	internal int CaptureSlotFromName(string capname)
	{
		return 0;
	}

	internal bool IsCaptureSlot(int i)
	{
		return false;
	}

	internal bool IsCaptureName(string capname)
	{
		return false;
	}

	internal bool UseOptionN()
	{
		return false;
	}

	internal bool UseOptionI()
	{
		return false;
	}

	internal bool UseOptionM()
	{
		return false;
	}

	internal bool UseOptionS()
	{
		return false;
	}

	internal bool UseOptionX()
	{
		return false;
	}

	internal bool UseOptionE()
	{
		return false;
	}

	internal static bool IsSpecial(char ch)
	{
		return false;
	}

	internal static bool IsStopperX(char ch)
	{
		return false;
	}

	internal static bool IsQuantifier(char ch)
	{
		return false;
	}

	internal bool IsTrueQuantifier()
	{
		return false;
	}

	internal static bool IsSpace(char ch)
	{
		return false;
	}

	internal void AddConcatenate(int pos, int cch, bool isReplacement)
	{
	}

	internal void PushGroup()
	{
	}

	internal void PopGroup()
	{
	}

	internal bool EmptyStack()
	{
		return false;
	}

	internal void StartGroup(RegexNode openGroup)
	{
	}

	internal void AddAlternate()
	{
	}

	internal void AddConcatenate()
	{
	}

	internal void AddConcatenate(bool lazy, int min, int max)
	{
	}

	internal RegexNode Unit()
	{
		return null;
	}

	internal void AddUnitOne(char ch)
	{
	}

	internal void AddUnitNotone(char ch)
	{
	}

	internal void AddUnitSet(string cc)
	{
	}

	internal void AddUnitNode(RegexNode node)
	{
	}

	internal void AddUnitType(int type)
	{
	}

	internal void AddGroup()
	{
	}

	internal void PushOptions()
	{
	}

	internal void PopOptions()
	{
	}

	internal bool EmptyOptionsStack()
	{
		return false;
	}

	internal void PopKeepOptions()
	{
	}

	internal ArgumentException MakeException(string message)
	{
		return null;
	}

	internal int Textpos()
	{
		return 0;
	}

	internal void Textto(int pos)
	{
	}

	internal char MoveRightGetChar()
	{
		return '\0';
	}

	internal void MoveRight()
	{
	}

	internal void MoveRight(int i)
	{
	}

	internal void MoveLeft()
	{
	}

	internal char CharAt(int i)
	{
		return '\0';
	}

	internal char RightChar()
	{
		return '\0';
	}

	internal char RightChar(int i)
	{
		return '\0';
	}

	internal int CharsRight()
	{
		return 0;
	}
}
