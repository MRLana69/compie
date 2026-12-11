using System;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

internal class X509Cert
{
	private Asn1Node TbsCertificate;

	public byte[] rawTBSCertificate;

	private string SerialNumber { set; }

	private DateTime ValidAfter { set; }

	private DateTime ValidBefore { set; }

	private RSAKey PubKey { set; }

	private bool SelfSigned { set; }

	public DistinguishedName Subject { get; private set; }

	public DistinguishedName Issuer { get; private set; }

	private Asn1Node Signature { set; }

	public X509Cert(Asn1Node n)
	{
	}

	private void ParseNode(Asn1Node root)
	{
	}

	private DateTime ParseTime(Asn1Node n)
	{
		return default;
	}
}
