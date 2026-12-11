namespace SYBO.Singletons;

public abstract class Singleton<T> where T : Singleton<T>
{
	private static T _instance;

	public static T Instance => null;

	public Singleton()
	{
	}

	public abstract void Initialize();

	public abstract void InitializeForEditor();
}
