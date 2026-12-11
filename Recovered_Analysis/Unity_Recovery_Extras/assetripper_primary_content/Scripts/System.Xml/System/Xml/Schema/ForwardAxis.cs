namespace System.Xml.Schema;

internal class ForwardAxis
{
	private DoubleLinkAxis topNode;

	private DoubleLinkAxis rootNode;

	private bool isAttribute;

	private bool isDss;

	private bool isSelfAxis;

	internal DoubleLinkAxis RootNode => null;

	internal DoubleLinkAxis TopNode => null;

	internal bool IsAttribute => false;

	internal bool IsDss => false;

	internal bool IsSelfAxis => false;

	public ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
	{
	}
}
