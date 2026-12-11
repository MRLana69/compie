namespace System.Runtime.Serialization;

[Serializable]
public struct StreamingContext
{
	internal object m_additionalContext = null;

	internal StreamingContextStates m_state = (StreamingContextStates)0;

	public object Context => null;

	public StreamingContextStates State => (StreamingContextStates)0;

	public StreamingContext(StreamingContextStates state)
	{
	}

	public StreamingContext(StreamingContextStates state, object additional)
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
}
