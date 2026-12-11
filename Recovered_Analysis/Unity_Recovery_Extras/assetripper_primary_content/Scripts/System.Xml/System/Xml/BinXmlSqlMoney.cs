namespace System.Xml;

internal struct BinXmlSqlMoney
{
	private long data = 0L;

	public BinXmlSqlMoney(int v)
	{
	}

	public BinXmlSqlMoney(long v)
	{
	}

	public decimal ToDecimal()
	{
		return 0m;
	}

	public override string ToString()
	{
		return null;
	}
}
