using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.UsedByNativeCode]
public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle>
{
	internal IntPtr m_Handle;

	internal uint m_Version;

	private static readonly PlayableOutputHandle m_Null;

	public static PlayableOutputHandle Null => default;

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal bool IsPlayableOutputOfType<T>()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
	{
		return false;
	}

	public override bool Equals(object p)
	{
		return false;
	}

	public bool Equals(PlayableOutputHandle other)
	{
		return false;
	}

	internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
	{
		return false;
	}

	[UnityEngine.Bindings.VisibleToOtherModules]
	internal bool IsValid()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Type GetPlayableOutputType()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void SetReferenceObject(Object target)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void SetUserData([UnityEngine.Writable] Object target)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal PlayableHandle GetSourcePlayable()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void SetSourcePlayable(PlayableHandle target, int port)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal int GetSourceOutputPort()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void SetWeight(float weight)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void PushNotification(PlayableHandle origin, INotification notification, object context)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void AddNotificationReceiver(INotificationReceiver receiver)
	{
	}

	private static bool IsValid_Injected(ref PlayableOutputHandle _unity_self)
	{
		return false;
	}

	private static Type GetPlayableOutputType_Injected(ref PlayableOutputHandle _unity_self)
	{
		return null;
	}

	private static void SetReferenceObject_Injected(ref PlayableOutputHandle _unity_self, Object target)
	{
	}

	private static void SetUserData_Injected(ref PlayableOutputHandle _unity_self, [UnityEngine.Writable] Object target)
	{
	}

	private static void GetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, out PlayableHandle ret)
	{
		ret = default;
	}

	private static void SetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle target, int port)
	{
	}

	private static int GetSourceOutputPort_Injected(ref PlayableOutputHandle _unity_self)
	{
		return 0;
	}

	private static void SetWeight_Injected(ref PlayableOutputHandle _unity_self, float weight)
	{
	}

	private static void PushNotification_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle origin, INotification notification, object context)
	{
	}

	private static void AddNotificationReceiver_Injected(ref PlayableOutputHandle _unity_self, INotificationReceiver receiver)
	{
	}
}
