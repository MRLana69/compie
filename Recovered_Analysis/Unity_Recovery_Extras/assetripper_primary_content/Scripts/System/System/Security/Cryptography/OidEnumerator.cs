using System.Collections;

namespace System.Security.Cryptography;

public sealed class OidEnumerator : IEnumerator
{
	private OidCollection m_oids;

	private int m_current;

	object IEnumerator.Current => null;

	internal OidEnumerator(OidCollection oids)
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}
