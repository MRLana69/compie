namespace System.Runtime.Serialization;

[Serializable]
internal class MemberHolder
{
	internal Type memberType;

	internal StreamingContext context;

	internal MemberHolder(Type type, StreamingContext ctx)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
