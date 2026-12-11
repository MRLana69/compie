using System.Text;

namespace Mono.Security.X509;

public class X509Extension
{
	protected string extnOid;

	protected bool extnCritical;

	protected ASN1 extnValue;

	public X509Extension(ASN1 asn1)
	{
	}

	protected virtual void Decode()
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

	private void WriteLine(StringBuilder sb, int n, int pos)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
