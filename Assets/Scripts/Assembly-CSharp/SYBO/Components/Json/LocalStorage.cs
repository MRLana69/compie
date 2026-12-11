namespace SYBO.Components.Json
{
	public class LocalStorage<T>
	{
		protected JsonContext _jsonContext;

		protected string _localUrl;

		private IStringStorage _stringStorage;

		private T _object;

		public T Object => default;

		public string LocalUrl => null;

		public bool CanLoad => false;

		public LocalStorage(T obj, string localUrl, JsonContext jsonContext = null, IStringStorage stringStorage = null)
		{
		}

		public void DeleteLocalFile()
		{
		}

		public bool Read()
		{
			return false;
		}

		public void ReadAndSerializeOnto(T targetObject)
		{
		}

		public bool Write()
		{
			return false;
		}

		public bool Clear()
		{
			return false;
		}
	}
}
