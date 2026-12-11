namespace System.ComponentModel;

public sealed class ListBindableAttribute : Attribute
{
	public static readonly ListBindableAttribute Yes;

	public static readonly ListBindableAttribute No;

	public static readonly ListBindableAttribute Default;

	private bool listBindable;

	private bool isDefault;

	public bool ListBindable => false;

	public ListBindableAttribute(bool listBindable)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool IsDefaultAttribute()
	{
		return false;
	}
}
