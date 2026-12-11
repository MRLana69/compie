using System;
using System.Threading.Tasks;

namespace Firebase.Platform;

internal sealed class FirebaseHandler
{
	internal class ApplicationFocusChangedEventArgs : EventArgs
	{
		public bool HasFocus { set; }
	}

	private static FirebaseMonoBehaviour firebaseMonoBehaviour;

	private static int tickCount;

	private static FirebaseHandler firebaseHandler;

	private EventHandler<EventArgs> Updated;

	internal Action UpdatedEventWrapper;

	private EventHandler<ApplicationFocusChangedEventArgs> ApplicationFocusChanged;

	public static IFirebaseAppUtils AppUtils { get; private set; }

	public static int TickCount => 0;

	private static Dispatcher ThreadDispatcher { get; set; }

	public bool IsPlayMode { get; set; }

	internal static FirebaseHandler DefaultInstance => null;

	static FirebaseHandler()
	{
	}

	private FirebaseHandler()
	{
	}

	internal void StartMonoBehaviour()
	{
	}

	internal void StopMonoBehaviour()
	{
	}

	public static TResult RunOnMainThread<TResult>(Func<TResult> f)
	{
		return default;
	}

	public static Task<TResult> RunOnMainThreadAsync<TResult>(Func<TResult> f)
	{
		return null;
	}

	internal static void CreatePartialOnMainThread(IFirebaseAppUtils appUtils)
	{
	}

	internal static void Create(IFirebaseAppUtils appUtils)
	{
	}

	internal void Update()
	{
	}

	internal void OnApplicationFocus(bool hasFocus)
	{
	}

	internal static void OnMonoBehaviourDestroyed(FirebaseMonoBehaviour behaviour)
	{
	}
}
