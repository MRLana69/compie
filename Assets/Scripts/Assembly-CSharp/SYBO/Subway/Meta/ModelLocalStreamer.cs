using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Subway.Meta
{
	public abstract class ModelLocalStreamer
	{
		protected int _currentVersion;

		protected Dictionary<int, ModelLocalStreamerEntry> _entries;

		protected FileStorage _storage;

		protected ProfileSerializer _serializer;

		protected string _path;

		protected Log _logger;

		protected ModelMigrators _migrator;

		public ModelLocalStreamer(int currentVersion, string path, FileStorage storage, ProfileSerializer serializer, ModelMigrators migrator, Log logger)
		{
		}

		public ModelLocalStreamer AddEntry(int version, ModelLocalStreamerEntry entry)
		{
			return null;
		}

		public abstract Task<ModelBase> Read(CancellationToken ct);

		public abstract Task Write(ModelBase model, CancellationToken ct);

		public abstract Task<ModelStoredData> GetStoredModel(ModelBase model, CancellationToken ct);

		public abstract ModelBase FromStoredData(ModelStoredData data);

		public void Delete()
		{
		}
	}
	public class ModelLocalStreamer<TOutputModel> : ModelLocalStreamer where TOutputModel : ModelBase, new()
	{
		public ModelLocalStreamer(int currentVersion, string path, FileStorage storage, ProfileSerializer serializer, ModelMigrators modelMigrator, ModelPatchers patcher, Log logger)
			: base(0, null, null, null, null, null)
		{
		}

		public override Task Write(ModelBase model, CancellationToken ct)
		{
			return null;
		}

		public override Task<ModelStoredData> GetStoredModel(ModelBase model, CancellationToken ct)
		{
			return null;
		}

		public override Task<ModelBase> Read(CancellationToken ct)
		{
			return null;
		}

		public override ModelBase FromStoredData(ModelStoredData data)
		{
			return null;
		}
	}
}
