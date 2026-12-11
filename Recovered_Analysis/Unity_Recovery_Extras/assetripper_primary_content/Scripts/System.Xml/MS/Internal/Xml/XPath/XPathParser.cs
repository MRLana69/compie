using System.Collections;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath;

internal class XPathParser
{
	private class ParamInfo
	{
		private Function.FunctionType ftype;

		private int minargs;

		private int maxargs;

		private XPathResultType[] argTypes;

		public Function.FunctionType FType => Function.FunctionType.FuncLast;

		public int Minargs => 0;

		public int Maxargs => 0;

		public XPathResultType[] ArgTypes => null;

		internal ParamInfo(Function.FunctionType ftype, int minargs, int maxargs, XPathResultType[] argTypes)
		{
		}
	}

	private XPathScanner scanner;

	private int parseDepth;

	private static readonly XPathResultType[] temparray1;

	private static readonly XPathResultType[] temparray2;

	private static readonly XPathResultType[] temparray3;

	private static readonly XPathResultType[] temparray4;

	private static readonly XPathResultType[] temparray5;

	private static readonly XPathResultType[] temparray6;

	private static readonly XPathResultType[] temparray7;

	private static readonly XPathResultType[] temparray8;

	private static readonly XPathResultType[] temparray9;

	private static Hashtable functionTable;

	private static Hashtable AxesTable;

	private XPathParser(XPathScanner scanner)
	{
	}

	public static AstNode ParseXPathExpresion(string xpathExpresion)
	{
		return null;
	}

	private AstNode ParseExpresion(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseOrExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseAndExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseEqualityExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseRelationalExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseAdditiveExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseMultiplicativeExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseUnaryExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseUnionExpr(AstNode qyInput)
	{
		return null;
	}

	private static bool IsNodeType(XPathScanner scaner)
	{
		return false;
	}

	private AstNode ParsePathExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseFilterExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParsePredicate(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseLocationPath(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseRelativeLocationPath(AstNode qyInput)
	{
		return null;
	}

	private static bool IsStep(XPathScanner.LexKind lexKind)
	{
		return false;
	}

	private AstNode ParseStep(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseNodeTest(AstNode qyInput, Axis.AxisType axisType, XPathNodeType nodeType)
	{
		return null;
	}

	private static bool IsPrimaryExpr(XPathScanner scanner)
	{
		return false;
	}

	private AstNode ParsePrimaryExpr(AstNode qyInput)
	{
		return null;
	}

	private AstNode ParseMethod(AstNode qyInput)
	{
		return null;
	}

	private void CheckToken(XPathScanner.LexKind t)
	{
	}

	private void PassToken(XPathScanner.LexKind t)
	{
	}

	private void NextLex()
	{
	}

	private bool TestOp(string op)
	{
		return false;
	}

	private void CheckNodeSet(XPathResultType t)
	{
	}

	private static Hashtable CreateFunctionTable()
	{
		return null;
	}

	private static Hashtable CreateAxesTable()
	{
		return null;
	}

	private Axis.AxisType GetAxis(XPathScanner scaner)
	{
		return Axis.AxisType.Ancestor;
	}
}
