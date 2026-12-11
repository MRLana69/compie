using System.IO;

namespace SYBO.Subway.Meta
{
	public abstract class ModelLocalStreamerEntry
	{
		public abstract ModelBase FromStream(Stream stream, ProfileSerializer serializer);
	}
	public class ModelLocalStreamerEntry<TOutputModel> : ModelLocalStreamerEntry where TOutputModel : ModelBase
	{
		public override ModelBase FromStream(Stream stream, ProfileSerializer serializer)
		{
			return null;
		}
	}
}
