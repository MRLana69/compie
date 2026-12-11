using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

internal class SignerInfo
{
	public int Version { get; private set; }

	private string IssuerSerialNumber { set; }

	private byte[] EncryptedDigest { set; }

	public SignerInfo(Asn1Node n)
	{
	}
}
