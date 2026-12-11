namespace System.Runtime.InteropServices;

[Serializable]
public enum GCHandleType
{
	Weak = 0,
	WeakTrackResurrection = 1,
	Normal = 2,
	Pinned = 3
}
