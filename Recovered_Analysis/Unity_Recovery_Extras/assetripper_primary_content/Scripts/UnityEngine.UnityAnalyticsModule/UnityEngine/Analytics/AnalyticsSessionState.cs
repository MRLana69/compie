using UnityEngine.Scripting;

namespace UnityEngine.Analytics;

[UnityEngine.Scripting.RequiredByNativeCode]
public enum AnalyticsSessionState
{
	kSessionStopped = 0,
	kSessionStarted = 1,
	kSessionPaused = 2,
	kSessionResumed = 3
}
