namespace UnityEngine;

public sealed class TextAreaAttribute : PropertyAttribute
{
	public readonly int minLines;

	public readonly int maxLines;

	public TextAreaAttribute(int minLines, int maxLines)
	{
	}
}
