using System.Security.Cryptography;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

internal class RSAKey
{
	private RSACryptoServiceProvider rsa { set; }

	public RSAKey(Asn1Node n)
	{
	}

	private RSACryptoServiceProvider ParseNode(Asn1Node n)
	{
		return null;
	}

	private string ToXML(string modulus, string exponent)
	{
		return null;
	}
}
