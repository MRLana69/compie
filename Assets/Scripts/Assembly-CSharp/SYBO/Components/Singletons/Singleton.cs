namespace SYBO.Components.Singletons
{
	public abstract class Singleton<T> where T : Singleton<T>
	{
		private static object _lockObject;

		private static T _instance;

		public static T Instance => null;

		public Singleton()
		{
		}

		public static T GetInstance()
		{
			return null;
		}

		public virtual void Initialize()
		{
		}
	}
}
