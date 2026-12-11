using System.IO;

namespace SYBO.Components.Base.Interfaces
{
	public interface ICryptoStreamFactory
	{
		Stream GetWriteStream(Stream plaintextStream);

		Stream GetReadStream(Stream encryptedStream);
	}
}
