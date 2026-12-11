namespace Mono.Security;

public sealed class PKCS7
{
	public class ContentInfo
	{
		private string contentType;

		private ASN1 content;

		public ASN1 ASN1 => null;

		public ASN1 Content
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string ContentType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ContentInfo()
		{
		}

		public ContentInfo(string oid)
		{
		}

		public ContentInfo(byte[] data)
		{
		}

		public ContentInfo(ASN1 asn1)
		{
		}

		internal ASN1 GetASN1()
		{
			return null;
		}
	}

	public class EncryptedData
	{
		private byte _version;

		private ContentInfo _content;

		private ContentInfo _encryptionAlgorithm;

		private byte[] _encrypted;

		public ContentInfo EncryptionAlgorithm => null;

		public byte[] EncryptedContent => null;

		public EncryptedData()
		{
		}

		public EncryptedData(ASN1 asn1)
		{
		}
	}
}
