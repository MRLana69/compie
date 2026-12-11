namespace System;

internal unsafe struct UnSafeCharBuffer(char* buffer, int bufferSize)
{
	private unsafe char* m_buffer = null;

	private int m_totalSize = 0;

	private int m_length = 0;

	public void AppendString(string stringToAppend)
	{
	}
}
