using System.IO;

namespace SYBO.Core.Settings;

public interface ISettingsSerializer
{
	T Deserialize<T>(Stream stream);
}
