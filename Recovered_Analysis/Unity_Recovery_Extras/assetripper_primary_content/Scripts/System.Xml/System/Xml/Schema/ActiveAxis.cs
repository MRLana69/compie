using System.Collections;

namespace System.Xml.Schema;

internal class ActiveAxis
{
	private int currentDepth;

	private bool isActive;

	private Asttree axisTree;

	private ArrayList axisStack;

	public int CurrentDepth => 0;

	internal void Reactivate()
	{
	}

	internal ActiveAxis(Asttree axisTree)
	{
	}

	public bool MoveToStartElement(string localname, string URN)
	{
		return false;
	}

	public virtual bool EndElement(string localname, string URN)
	{
		return false;
	}

	public bool MoveToAttribute(string localname, string URN)
	{
		return false;
	}
}
