using Data.Save.Internal;

namespace Data.Save
{
	public abstract class DataManager<T> where T : DataManager<T>, new()
	{
		private static T _instance;

		protected static T instance => null;

		protected static LocalData local => null;

		protected static CloudData cloud => null;

		protected static LocalDebugData localDebug => null;

		protected SaveGame save { get; private set; }

		public void SetSaveGame(SaveGame save)
		{
		}

		private void OnSaveGameChanged()
		{
		}
	}
}
