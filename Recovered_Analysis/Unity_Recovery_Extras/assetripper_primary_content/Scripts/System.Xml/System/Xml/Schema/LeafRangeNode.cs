namespace System.Xml.Schema;

internal sealed class LeafRangeNode : LeafNode
{
	private decimal min;

	private decimal max;

	private BitSet nextIteration;

	public decimal Max => 0m;

	public decimal Min => 0m;

	public BitSet NextIteration
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool IsRangeNode => false;

	public LeafRangeNode(decimal min, decimal max)
		: base(0)
	{
	}

	public LeafRangeNode(int pos, decimal min, decimal max)
		: base(0)
	{
	}

	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
	{
	}
}
