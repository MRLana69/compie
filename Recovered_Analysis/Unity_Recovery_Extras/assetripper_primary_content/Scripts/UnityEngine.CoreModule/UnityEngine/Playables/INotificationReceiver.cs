using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public interface INotificationReceiver
{
	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnNotify(Playable origin, INotification notification, object context);
}
