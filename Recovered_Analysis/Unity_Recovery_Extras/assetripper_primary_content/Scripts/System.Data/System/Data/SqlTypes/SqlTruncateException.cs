namespace System.Data.SqlTypes;

[Serializable]
public sealed class SqlTruncateException : SqlTypeException
{
	public SqlTruncateException()
	{
	}

	public SqlTruncateException(string message, Exception e)
	{
	}
}
