namespace System.Data.SqlTypes;

[Serializable]
public sealed class SqlNullValueException : SqlTypeException
{
	public SqlNullValueException()
	{
	}

	public SqlNullValueException(string message, Exception e)
	{
	}
}
