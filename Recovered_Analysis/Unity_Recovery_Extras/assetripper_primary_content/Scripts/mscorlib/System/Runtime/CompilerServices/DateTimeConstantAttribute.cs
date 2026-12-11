namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class DateTimeConstantAttribute : CustomConstantAttribute
{
	private DateTime date;

	public override object Value => null;
}
