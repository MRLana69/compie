using System;
using System.Collections;

namespace Mono.Security.X509;

[Serializable]
internal class X509CertificateCollection : CollectionBase, IEnumerable
{
	public class X509CertificateEnumerator : IEnumerator
	{
		private IEnumerator enumerator;

		public X509Certificate Current => null;

		object IEnumerator.Current => null;

		public X509CertificateEnumerator(X509CertificateCollection mappings)
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	public X509Certificate get_Item(int index)
	{
		return null;
	}

	public int Add(X509Certificate value)
	{
		return 0;
	}

	public void AddRange(X509CertificateCollection value)
	{
	}

	public bool Contains(X509Certificate value)
	{
		return false;
	}

	public new X509CertificateEnumerator GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int IndexOf(X509Certificate value)
	{
		return 0;
	}

	private bool Compare(byte[] array1, byte[] array2)
	{
		return false;
	}
}
