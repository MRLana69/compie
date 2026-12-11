using System.Xml.XPath;

namespace MS.Internal.Xml.XPath;

internal class Operator : AstNode
{
	public enum Op
	{
		INVALID = 0,
		OR = 1,
		AND = 2,
		EQ = 3,
		NE = 4,
		LT = 5,
		LE = 6,
		GT = 7,
		GE = 8,
		PLUS = 9,
		MINUS = 10,
		MUL = 11,
		DIV = 12,
		MOD = 13,
		UNION = 14
	}

	private static Op[] invertOp;

	private Op opType;

	private AstNode opnd1;

	private AstNode opnd2;

	public override AstType Type => AstType.Axis;

	public override XPathResultType ReturnType => XPathResultType.Number;

	public Operator(Op op, AstNode opnd1, AstNode opnd2)
	{
	}
}
