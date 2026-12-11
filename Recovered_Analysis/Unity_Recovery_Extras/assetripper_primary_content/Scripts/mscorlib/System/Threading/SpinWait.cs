namespace System.Threading;

public struct SpinWait
{
	private int m_count;

	public bool NextSpinWillYield => false;

	public void SpinOnce()
	{
	}
}
